-- Виконати один раз у новій базі trading_company_14_mvc.
BEGIN;
CREATE TABLE app_roles (role_id INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY, name VARCHAR(40) NOT NULL UNIQUE);
CREATE TABLE app_users (user_id INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY, login VARCHAR(100) NOT NULL UNIQUE,
 role_id INTEGER NOT NULL REFERENCES app_roles(role_id) ON DELETE RESTRICT,
 password_salt BYTEA NOT NULL, password_hash BYTEA NOT NULL, iterations INTEGER NOT NULL CHECK(iterations >= 100000), is_enabled BOOLEAN NOT NULL DEFAULT TRUE);
INSERT INTO app_roles(name) VALUES ('WarehouseManager'), ('Viewer');
-- Навчальні акаунти. Хеш PBKDF2-HMAC-SHA256, 600000 ітерацій.
INSERT INTO app_users(login,role_id,password_salt,password_hash,iterations) SELECT 'manager',role_id,decode('f1b76de9214bdbc1d9bba1ecdb378cfe','hex'),decode('adc9706ee88361656f64d0d17987c6b27201bccab71c5b65e7160a86f4bc97fa','hex'),600000 FROM app_roles WHERE name='WarehouseManager';
INSERT INTO app_users(login,role_id,password_salt,password_hash,iterations) SELECT 'viewer',role_id,decode('40a595aafc3ce25a44da3900f11f6097','hex'),decode('76198ffc20324dd79bed057e6028ee384943d854abb632d42c7fcb221f924504','hex'),600000 FROM app_roles WHERE name='Viewer';
COMMIT;
