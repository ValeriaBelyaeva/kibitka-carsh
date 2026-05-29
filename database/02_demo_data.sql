INSERT INTO users (id, full_name, phone_number, status, balance) VALUES
    ('7d6aa64c-38c4-4d74-8a46-4fa45510dce7', 'Demo Rider', '+79990000000', 'Active', 2800.00),
    ('f9e96ac4-f46c-4e31-ba51-37e276b397be', 'Ivan Sidorov', '+79998887766', 'Active', 5200.00),
    ('3e951249-89ba-41b6-a2b2-7d72f5597524', 'Olga Petrova', '+79991112233', 'Active', 980.00)
ON CONFLICT (id) DO NOTHING;

INSERT INTO driver_profiles (id, user_id, license_number, license_issued_at, license_expires_at, status, verified_at) VALUES
    ('36cf30c7-3a4f-4e5a-8d90-21259b41dc10', '7d6aa64c-38c4-4d74-8a46-4fa45510dce7', '77DEMO000001', DATE '2022-05-01', DATE '2032-05-01', 'Verified', now()),
    ('314a1ed6-e82d-4dd3-9af1-17241d32f67d', 'f9e96ac4-f46c-4e31-ba51-37e276b397be', '77IVAN000002', DATE '2020-03-12', DATE '2030-03-12', 'Verified', now()),
    ('e59b4dc2-f1e1-43fa-9bcf-7fbd1f8a934b', '3e951249-89ba-41b6-a2b2-7d72f5597524', '77OLGA000003', DATE '2021-10-20', DATE '2031-10-20', 'Verified', now())
ON CONFLICT (id) DO NOTHING;

INSERT INTO tariffs (id, name, unlock_fee, minute_fee, kilometer_fee, is_active) VALUES
    ('74942949-14ff-45d2-a11a-a69b2878868c', 'Base demo tariff', 79.00, 12.00, 18.00, true)
ON CONFLICT (id) DO NOTHING;

INSERT INTO cars (id, brand, model, plate_number, accent_color, battery_percent, status, latitude, longitude) VALUES
    ('d95dd3fb-5c4b-467e-a7fb-a5f26f6d6aa3', 'Volkswagen', 'ID.3', 'A111AA77', '#1F78FF', 73, 'Available', 59.93694, 30.31456),
    ('bc60f2f8-5964-4f4f-a258-9c4259be2bc2', 'Geely', 'Coolray', 'M202MM77', '#0F9D58', 88, 'Available', 59.93093, 30.35241),
    ('4d5586b4-cf40-48a6-aef8-c3f8f8c5602b', 'Toyota', 'Corolla', 'E303EE77', '#F4B400', 61, 'Available', 59.95165, 30.31684),
    ('0ca92258-f71d-4f2a-a21c-b43d7448f5f2', 'Hyundai', 'Solaris', 'K404KK77', '#D93025', 49, 'Maintenance', 59.91845, 30.31916)
ON CONFLICT (id) DO NOTHING;
