CREATE EXTENSION IF NOT EXISTS pgcrypto;

CREATE TABLE users (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    full_name VARCHAR(120) NOT NULL,
    phone_number VARCHAR(20) NOT NULL UNIQUE,
    status VARCHAR(20) NOT NULL DEFAULT 'Active',
    balance NUMERIC(12,2) NOT NULL DEFAULT 0,
    active_trip_id UUID NULL,
    created_at TIMESTAMPTZ NOT NULL DEFAULT now(),
    updated_at TIMESTAMPTZ NOT NULL DEFAULT now(),
    CONSTRAINT ck_users_status CHECK (status IN ('Active', 'Suspended', 'Blocked')),
    CONSTRAINT ck_users_balance CHECK (balance >= 0)
);

CREATE TABLE driver_profiles (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    user_id UUID NOT NULL UNIQUE REFERENCES users(id) ON DELETE CASCADE,
    license_number VARCHAR(40) NOT NULL UNIQUE,
    license_issued_at DATE NOT NULL,
    license_expires_at DATE NOT NULL,
    status VARCHAR(20) NOT NULL DEFAULT 'Pending',
    verified_at TIMESTAMPTZ NULL,
    rejection_reason TEXT NULL,
    created_at TIMESTAMPTZ NOT NULL DEFAULT now(),
    updated_at TIMESTAMPTZ NOT NULL DEFAULT now(),
    CONSTRAINT ck_driver_profiles_status CHECK (status IN ('Pending', 'Verified', 'Rejected')),
    CONSTRAINT ck_driver_profiles_dates CHECK (license_expires_at > license_issued_at)
);

CREATE TABLE cars (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    brand VARCHAR(80) NOT NULL,
    model VARCHAR(80) NOT NULL,
    plate_number VARCHAR(20) NOT NULL UNIQUE,
    accent_color VARCHAR(16) NOT NULL,
    battery_percent INT NOT NULL,
    status VARCHAR(20) NOT NULL DEFAULT 'Available',
    latitude DOUBLE PRECISION NOT NULL,
    longitude DOUBLE PRECISION NOT NULL,
    assigned_user_id UUID NULL REFERENCES users(id),
    assigned_trip_id UUID NULL,
    created_at TIMESTAMPTZ NOT NULL DEFAULT now(),
    updated_at TIMESTAMPTZ NOT NULL DEFAULT now(),
    CONSTRAINT ck_cars_battery CHECK (battery_percent BETWEEN 0 AND 100),
    CONSTRAINT ck_cars_status CHECK (status IN ('Available', 'Reserved', 'OnTrip', 'Maintenance')),
    CONSTRAINT ck_cars_latitude CHECK (latitude BETWEEN -90 AND 90),
    CONSTRAINT ck_cars_longitude CHECK (longitude BETWEEN -180 AND 180)
);

CREATE TABLE tariffs (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    name VARCHAR(80) NOT NULL UNIQUE,
    unlock_fee NUMERIC(10,2) NOT NULL,
    minute_fee NUMERIC(10,2) NOT NULL,
    kilometer_fee NUMERIC(10,2) NOT NULL,
    is_active BOOLEAN NOT NULL DEFAULT false,
    created_at TIMESTAMPTZ NOT NULL DEFAULT now(),
    updated_at TIMESTAMPTZ NOT NULL DEFAULT now(),
    CONSTRAINT ck_tariffs_unlock_fee CHECK (unlock_fee >= 0),
    CONSTRAINT ck_tariffs_minute_fee CHECK (minute_fee >= 0),
    CONSTRAINT ck_tariffs_kilometer_fee CHECK (kilometer_fee >= 0)
);

CREATE UNIQUE INDEX ux_tariffs_single_active ON tariffs (is_active) WHERE is_active;

CREATE TABLE bookings (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    user_id UUID NOT NULL REFERENCES users(id),
    car_id UUID NOT NULL REFERENCES cars(id),
    status VARCHAR(20) NOT NULL DEFAULT 'Active',
    created_at TIMESTAMPTZ NOT NULL DEFAULT now(),
    expires_at TIMESTAMPTZ NOT NULL,
    confirmed_at TIMESTAMPTZ NULL,
    cancelled_at TIMESTAMPTZ NULL,
    updated_at TIMESTAMPTZ NOT NULL DEFAULT now(),
    CONSTRAINT ck_bookings_status CHECK (status IN ('Active', 'Confirmed', 'Expired', 'Cancelled')),
    CONSTRAINT ck_bookings_expiry CHECK (expires_at > created_at)
);

CREATE UNIQUE INDEX ux_bookings_one_active_per_user ON bookings (user_id) WHERE status = 'Active';
CREATE UNIQUE INDEX ux_bookings_one_active_per_car ON bookings (car_id) WHERE status = 'Active';
CREATE INDEX idx_bookings_active_lookup ON bookings (user_id, car_id, expires_at) WHERE status = 'Active';

CREATE TABLE trips (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    booking_id UUID NULL UNIQUE REFERENCES bookings(id),
    user_id UUID NOT NULL REFERENCES users(id),
    car_id UUID NOT NULL REFERENCES cars(id),
    tariff_id UUID NOT NULL REFERENCES tariffs(id),
    status VARCHAR(20) NOT NULL DEFAULT 'InProgress',
    started_at TIMESTAMPTZ NOT NULL DEFAULT now(),
    completed_at TIMESTAMPTZ NULL,
    start_latitude DOUBLE PRECISION NOT NULL,
    start_longitude DOUBLE PRECISION NOT NULL,
    finish_latitude DOUBLE PRECISION NULL,
    finish_longitude DOUBLE PRECISION NULL,
    total_distance_km DOUBLE PRECISION NOT NULL DEFAULT 0,
    total_price NUMERIC(12,2) NOT NULL DEFAULT 0,
    created_at TIMESTAMPTZ NOT NULL DEFAULT now(),
    updated_at TIMESTAMPTZ NOT NULL DEFAULT now(),
    CONSTRAINT ck_trips_status CHECK (status IN ('InProgress', 'Completed', 'Cancelled')),
    CONSTRAINT ck_trips_total_distance CHECK (total_distance_km >= 0),
    CONSTRAINT ck_trips_total_price CHECK (total_price >= 0),
    CONSTRAINT ck_trips_start_latitude CHECK (start_latitude BETWEEN -90 AND 90),
    CONSTRAINT ck_trips_start_longitude CHECK (start_longitude BETWEEN -180 AND 180),
    CONSTRAINT ck_trips_finish_latitude CHECK (finish_latitude IS NULL OR finish_latitude BETWEEN -90 AND 90),
    CONSTRAINT ck_trips_finish_longitude CHECK (finish_longitude IS NULL OR finish_longitude BETWEEN -180 AND 180),
    CONSTRAINT ck_trips_completed_at CHECK (completed_at IS NULL OR completed_at >= started_at)
);

CREATE UNIQUE INDEX ux_trips_one_active_per_user ON trips (user_id) WHERE status = 'InProgress';
CREATE UNIQUE INDEX ux_trips_one_active_per_car ON trips (car_id) WHERE status = 'InProgress';
CREATE INDEX idx_trips_user_history ON trips (user_id, started_at DESC);
CREATE INDEX idx_trips_car_history ON trips (car_id, started_at DESC);

ALTER TABLE users
    ADD CONSTRAINT fk_users_active_trip
    FOREIGN KEY (active_trip_id) REFERENCES trips(id);

ALTER TABLE cars
    ADD CONSTRAINT fk_cars_assigned_trip
    FOREIGN KEY (assigned_trip_id) REFERENCES trips(id) DEFERRABLE INITIALLY DEFERRED;

CREATE TABLE trip_checkpoints (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    trip_id UUID NOT NULL REFERENCES trips(id) ON DELETE CASCADE,
    sequence_index INT NOT NULL,
    latitude DOUBLE PRECISION NOT NULL,
    longitude DOUBLE PRECISION NOT NULL,
    timestamp_utc TIMESTAMPTZ NOT NULL,
    created_at TIMESTAMPTZ NOT NULL DEFAULT now(),
    CONSTRAINT ux_trip_checkpoints_sequence UNIQUE (trip_id, sequence_index),
    CONSTRAINT ck_trip_checkpoints_sequence CHECK (sequence_index >= 0),
    CONSTRAINT ck_trip_checkpoints_latitude CHECK (latitude BETWEEN -90 AND 90),
    CONSTRAINT ck_trip_checkpoints_longitude CHECK (longitude BETWEEN -180 AND 180)
);

CREATE TABLE payments (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    trip_id UUID NOT NULL UNIQUE REFERENCES trips(id),
    user_id UUID NOT NULL REFERENCES users(id),
    amount NUMERIC(12,2) NOT NULL,
    status VARCHAR(20) NOT NULL DEFAULT 'Captured',
    payment_method VARCHAR(40) NOT NULL DEFAULT 'DemoWallet',
    provider_reference VARCHAR(120) NULL,
    created_at TIMESTAMPTZ NOT NULL DEFAULT now(),
    captured_at TIMESTAMPTZ NULL,
    CONSTRAINT ck_payments_amount CHECK (amount >= 0),
    CONSTRAINT ck_payments_status CHECK (status IN ('Pending', 'Captured', 'Failed', 'Refunded'))
);

CREATE INDEX idx_cars_available_location ON cars (status, latitude, longitude) WHERE status = 'Available';
CREATE INDEX idx_driver_profiles_user_status ON driver_profiles (user_id, status);
CREATE INDEX idx_payments_user_created ON payments (user_id, created_at DESC);

CREATE OR REPLACE FUNCTION set_updated_at()
RETURNS TRIGGER AS $$
BEGIN
    NEW.updated_at = now();
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_users_updated_at
BEFORE UPDATE ON users
FOR EACH ROW EXECUTE FUNCTION set_updated_at();

CREATE TRIGGER trg_driver_profiles_updated_at
BEFORE UPDATE ON driver_profiles
FOR EACH ROW EXECUTE FUNCTION set_updated_at();

CREATE TRIGGER trg_cars_updated_at
BEFORE UPDATE ON cars
FOR EACH ROW EXECUTE FUNCTION set_updated_at();

CREATE TRIGGER trg_tariffs_updated_at
BEFORE UPDATE ON tariffs
FOR EACH ROW EXECUTE FUNCTION set_updated_at();

CREATE TRIGGER trg_bookings_updated_at
BEFORE UPDATE ON bookings
FOR EACH ROW EXECUTE FUNCTION set_updated_at();

CREATE TRIGGER trg_trips_updated_at
BEFORE UPDATE ON trips
FOR EACH ROW EXECUTE FUNCTION set_updated_at();

CREATE OR REPLACE FUNCTION calculate_trip_price(
    p_tariff_id UUID,
    p_started_at TIMESTAMPTZ,
    p_completed_at TIMESTAMPTZ,
    p_distance_km DOUBLE PRECISION
)
RETURNS NUMERIC(12,2) AS $$
DECLARE
    v_unlock_fee NUMERIC(10,2);
    v_minute_fee NUMERIC(10,2);
    v_kilometer_fee NUMERIC(10,2);
    v_billable_minutes NUMERIC(12,2);
BEGIN
    IF p_completed_at IS NULL OR p_completed_at < p_started_at THEN
        RAISE EXCEPTION 'Completed time must be later than trip start time';
    END IF;

    IF p_distance_km < 0 THEN
        RAISE EXCEPTION 'Trip distance cannot be negative';
    END IF;

    SELECT unlock_fee, minute_fee, kilometer_fee
    INTO v_unlock_fee, v_minute_fee, v_kilometer_fee
    FROM tariffs
    WHERE id = p_tariff_id;

    IF NOT FOUND THEN
        RAISE EXCEPTION 'Tariff % was not found', p_tariff_id;
    END IF;

    v_billable_minutes = CEIL(EXTRACT(EPOCH FROM (p_completed_at - p_started_at)) / 60.0);

    RETURN ROUND(v_unlock_fee + (v_billable_minutes * v_minute_fee) + (p_distance_km::NUMERIC * v_kilometer_fee), 2);
END;
$$ LANGUAGE plpgsql;

CREATE OR REPLACE FUNCTION handle_booking_status_change()
RETURNS TRIGGER AS $$
BEGIN
    IF NEW.status = 'Active' THEN
        UPDATE cars
        SET status = 'Reserved', assigned_user_id = NEW.user_id
        WHERE id = NEW.car_id AND status = 'Available';

        IF NOT FOUND THEN
            RAISE EXCEPTION 'Car % is not available for booking', NEW.car_id;
        END IF;
    ELSIF NEW.status IN ('Cancelled', 'Expired') THEN
        UPDATE cars
        SET status = 'Available', assigned_user_id = NULL
        WHERE id = NEW.car_id AND status = 'Reserved' AND assigned_user_id = NEW.user_id;
    ELSIF NEW.status = 'Confirmed' THEN
        NEW.confirmed_at = COALESCE(NEW.confirmed_at, now());
    END IF;

    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_bookings_status_insert
BEFORE INSERT ON bookings
FOR EACH ROW EXECUTE FUNCTION handle_booking_status_change();

CREATE TRIGGER trg_bookings_status_update
BEFORE UPDATE OF status ON bookings
FOR EACH ROW EXECUTE FUNCTION handle_booking_status_change();

CREATE OR REPLACE FUNCTION handle_trip_status_change()
RETURNS TRIGGER AS $$
BEGIN
    IF NEW.status = 'InProgress' THEN
        UPDATE cars
        SET status = 'OnTrip', assigned_user_id = NEW.user_id, assigned_trip_id = NEW.id
        WHERE id = NEW.car_id AND status IN ('Reserved', 'Available') AND (assigned_user_id IS NULL OR assigned_user_id = NEW.user_id);

        IF NOT FOUND THEN
            RAISE EXCEPTION 'Car % cannot be moved to trip state', NEW.car_id;
        END IF;

        IF NEW.booking_id IS NOT NULL THEN
            UPDATE bookings
            SET status = 'Confirmed', confirmed_at = now()
            WHERE id = NEW.booking_id AND status = 'Active';
        END IF;
    ELSIF NEW.status = 'Completed' THEN
        NEW.completed_at = COALESCE(NEW.completed_at, now());
        NEW.total_price = calculate_trip_price(NEW.tariff_id, NEW.started_at, NEW.completed_at, NEW.total_distance_km);

        UPDATE cars
        SET status = 'Available',
            assigned_user_id = NULL,
            assigned_trip_id = NULL,
            latitude = COALESCE(NEW.finish_latitude, latitude),
            longitude = COALESCE(NEW.finish_longitude, longitude)
        WHERE id = NEW.car_id;
    ELSIF NEW.status = 'Cancelled' THEN
        UPDATE cars
        SET status = 'Available', assigned_user_id = NULL, assigned_trip_id = NULL
        WHERE id = NEW.car_id;
    END IF;

    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_trips_status_insert
BEFORE INSERT ON trips
FOR EACH ROW EXECUTE FUNCTION handle_trip_status_change();

CREATE TRIGGER trg_trips_status_update
BEFORE UPDATE OF status ON trips
FOR EACH ROW
WHEN (OLD.status IS DISTINCT FROM NEW.status)
EXECUTE FUNCTION handle_trip_status_change();

CREATE OR REPLACE FUNCTION expire_old_bookings()
RETURNS INT AS $$
DECLARE
    v_expired_count INT;
BEGIN
    UPDATE bookings
    SET status = 'Expired', cancelled_at = now()
    WHERE status = 'Active' AND expires_at <= now();

    GET DIAGNOSTICS v_expired_count = ROW_COUNT;
    RETURN v_expired_count;
END;
$$ LANGUAGE plpgsql;

CREATE VIEW v_available_cars AS
SELECT
    c.id,
    c.brand,
    c.model,
    c.plate_number,
    c.battery_percent,
    c.latitude,
    c.longitude,
    c.accent_color,
    t.unlock_fee,
    t.minute_fee,
    t.kilometer_fee
FROM cars c
CROSS JOIN LATERAL (
    SELECT unlock_fee, minute_fee, kilometer_fee
    FROM tariffs
    WHERE is_active
    LIMIT 1
) t
WHERE c.status = 'Available';

CREATE VIEW v_trip_history AS
SELECT
    tr.id AS trip_id,
    u.id AS user_id,
    u.full_name,
    u.phone_number,
    c.plate_number,
    c.brand,
    c.model,
    tr.status,
    tr.started_at,
    tr.completed_at,
    tr.total_distance_km,
    tr.total_price,
    p.status AS payment_status,
    p.amount AS payment_amount
FROM trips tr
JOIN users u ON u.id = tr.user_id
JOIN cars c ON c.id = tr.car_id
LEFT JOIN payments p ON p.trip_id = tr.id;

CREATE VIEW v_car_usage_analytics AS
SELECT
    c.id AS car_id,
    c.plate_number,
    c.brand,
    c.model,
    COUNT(tr.id) FILTER (WHERE tr.status = 'Completed') AS completed_trips_count,
    COALESCE(SUM(tr.total_distance_km) FILTER (WHERE tr.status = 'Completed'), 0) AS total_distance_km,
    COALESCE(SUM(tr.total_price) FILTER (WHERE tr.status = 'Completed'), 0) AS revenue_total,
    COALESCE(AVG(tr.total_price) FILTER (WHERE tr.status = 'Completed'), 0) AS average_trip_price
FROM cars c
LEFT JOIN trips tr ON tr.car_id = c.id
GROUP BY c.id, c.plate_number, c.brand, c.model;
