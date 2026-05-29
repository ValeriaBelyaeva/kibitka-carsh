-- Демонстрационный сценарий ТЗ:
-- пользователь -> водительский профиль -> автомобиль -> тариф -> бронирование -> поездка -> платёж.

DO $$
DECLARE
    v_user_id UUID := '7d6aa64c-38c4-4d74-8a46-4fa45510dce7';
    v_car_id UUID := 'd95dd3fb-5c4b-467e-a7fb-a5f26f6d6aa3';
    v_tariff_id UUID := '74942949-14ff-45d2-a11a-a69b2878868c';
    v_booking_id UUID := '9e558119-9c6f-4f6c-b47a-52d7c38f7173';
    v_trip_id UUID := '2f9bf8e7-6a5a-4f41-80cc-4b86a6be45ae';
    v_trip_price NUMERIC(12,2);
BEGIN
    INSERT INTO bookings (id, user_id, car_id, status, expires_at)
    VALUES (v_booking_id, v_user_id, v_car_id, 'Active', now() + INTERVAL '10 minutes')
    ON CONFLICT (id) DO NOTHING;

    INSERT INTO trips (
        id,
        booking_id,
        user_id,
        car_id,
        tariff_id,
        status,
        started_at,
        start_latitude,
        start_longitude
    )
    VALUES (
        v_trip_id,
        v_booking_id,
        v_user_id,
        v_car_id,
        v_tariff_id,
        'InProgress',
        now() - INTERVAL '11 minutes',
        59.93694,
        30.31456
    )
    ON CONFLICT (id) DO NOTHING;

    INSERT INTO trip_checkpoints (trip_id, sequence_index, latitude, longitude, timestamp_utc) VALUES
        (v_trip_id, 0, 59.93694, 30.31456, now() - INTERVAL '11 minutes'),
        (v_trip_id, 1, 59.93760, 30.32021, now() - INTERVAL '8 minutes'),
        (v_trip_id, 2, 59.93834, 30.32698, now() - INTERVAL '5 minutes'),
        (v_trip_id, 3, 59.93951, 30.33446, now() - INTERVAL '2 minutes')
    ON CONFLICT (trip_id, sequence_index) DO NOTHING;

    UPDATE trips
    SET status = 'Completed',
        completed_at = now(),
        finish_latitude = 59.93951,
        finish_longitude = 30.33446,
        total_distance_km = 1.15
    WHERE id = v_trip_id AND status = 'InProgress';

    SELECT total_price INTO v_trip_price FROM trips WHERE id = v_trip_id;

    INSERT INTO payments (id, trip_id, user_id, amount, status, payment_method, provider_reference, captured_at)
    VALUES ('4f6df6c7-4aa1-44f1-8f88-4c2e567154a2', v_trip_id, v_user_id, v_trip_price, 'Captured', 'DemoWallet', 'demo-payment-0001', now())
    ON CONFLICT (trip_id) DO NOTHING;
END $$;

SELECT * FROM v_trip_history ORDER BY started_at DESC;
SELECT * FROM v_car_usage_analytics ORDER BY revenue_total DESC;
