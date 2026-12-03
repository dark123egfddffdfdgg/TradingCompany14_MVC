-- Демонстраційні вигадані дані. Запустити один раз після створення таблиць.
BEGIN;
INSERT INTO suppliers (name, phone, email) VALUES
('Галич-Трейд', '+38000000001', 'supplier01@example.com'),
('Львів Снаб', '+38000000002', 'supplier02@example.com'),
('Вектор', '+38000000003', 'supplier03@example.com'),
('Джерело', '+38000000004', 'supplier04@example.com'),
('Оріон', '+38000000005', 'supplier05@example.com'),
('Світанок', '+38000000006', 'supplier06@example.com'),
('Альфа', '+38000000007', 'supplier07@example.com'),
('Смак', '+38000000008', 'supplier08@example.com'),
('Добробут', '+38000000009', 'supplier09@example.com'),
('Логістик Плюс', '+38000000010', 'supplier10@example.com'),
('Промінь', '+38000000011', 'supplier11@example.com'),
('Захід Поставка', '+38000000012', 'supplier12@example.com'),
('Еко Трейд', '+38000000013', 'supplier13@example.com'),
('Форвард', '+38000000014', 'supplier14@example.com'),
('Гурт Сервіс', '+38000000015', 'supplier15@example.com'),
('Карпати', '+38000000016', 'supplier16@example.com'),
('Партнер', '+38000000017', 'supplier17@example.com'),
('Меридіан', '+38000000018', 'supplier18@example.com'),
('Оберіг', '+38000000019', 'supplier19@example.com'),
('Гранд', '+38000000020', 'supplier20@example.com');

INSERT INTO products (name, sku, unit_price, stock_quantity) VALUES
('Кава зернова', 'SKU-001', 33.50, 7),
('Чай чорний', 'SKU-002', 46.50, 14),
('Чай зелений', 'SKU-003', 59.50, 21),
('Цукор', 'SKU-004', 72.50, 28),
('Молоко', 'SKU-005', 85.50, 35),
('Вершки', 'SKU-006', 98.50, 42),
('Борошно', 'SKU-007', 111.50, 49),
('Рис', 'SKU-008', 124.50, 56),
('Макарони', 'SKU-009', 137.50, 63),
('Олія', 'SKU-010', 150.50, 70),
('Сіль', 'SKU-011', 163.50, 77),
('Перець', 'SKU-012', 176.50, 84),
('Шоколад', 'SKU-013', 189.50, 91),
('Какао', 'SKU-014', 202.50, 98),
('Мед', 'SKU-015', 215.50, 105),
('Сир', 'SKU-016', 228.50, 112),
('Масло', 'SKU-017', 241.50, 119),
('Сік яблучний', 'SKU-018', 254.50, 126),
('Вода мінеральна', 'SKU-019', 267.50, 133),
('Серветки', 'SKU-020', 280.50, 140);

-- Замовлення 1 та його позиція: RETURNING передає створений ключ.
WITH new_order AS (
    INSERT INTO purchase_orders (supplier_id, order_date, status)
    SELECT supplier_id, DATE '2026-11-01', 'Draft' FROM suppliers WHERE email = 'supplier01@example.com'
    RETURNING order_id
)
INSERT INTO purchase_order_items (order_id, product_id, quantity, unit_price)
SELECT new_order.order_id, products.product_id, 3, products.unit_price
FROM new_order CROSS JOIN products WHERE products.sku = 'SKU-001';

-- Замовлення 2 та його позиція: RETURNING передає створений ключ.
WITH new_order AS (
    INSERT INTO purchase_orders (supplier_id, order_date, status)
    SELECT supplier_id, DATE '2026-11-02', 'Ordered' FROM suppliers WHERE email = 'supplier02@example.com'
    RETURNING order_id
)
INSERT INTO purchase_order_items (order_id, product_id, quantity, unit_price)
SELECT new_order.order_id, products.product_id, 4, products.unit_price
FROM new_order CROSS JOIN products WHERE products.sku = 'SKU-002';

-- Замовлення 3 та його позиція: RETURNING передає створений ключ.
WITH new_order AS (
    INSERT INTO purchase_orders (supplier_id, order_date, status)
    SELECT supplier_id, DATE '2026-11-03', 'Delivered' FROM suppliers WHERE email = 'supplier03@example.com'
    RETURNING order_id
)
INSERT INTO purchase_order_items (order_id, product_id, quantity, unit_price)
SELECT new_order.order_id, products.product_id, 5, products.unit_price
FROM new_order CROSS JOIN products WHERE products.sku = 'SKU-003';

-- Замовлення 4 та його позиція: RETURNING передає створений ключ.
WITH new_order AS (
    INSERT INTO purchase_orders (supplier_id, order_date, status)
    SELECT supplier_id, DATE '2026-11-04', 'Cancelled' FROM suppliers WHERE email = 'supplier04@example.com'
    RETURNING order_id
)
INSERT INTO purchase_order_items (order_id, product_id, quantity, unit_price)
SELECT new_order.order_id, products.product_id, 6, products.unit_price
FROM new_order CROSS JOIN products WHERE products.sku = 'SKU-004';

-- Замовлення 5 та його позиція: RETURNING передає створений ключ.
WITH new_order AS (
    INSERT INTO purchase_orders (supplier_id, order_date, status)
    SELECT supplier_id, DATE '2026-11-05', 'Draft' FROM suppliers WHERE email = 'supplier05@example.com'
    RETURNING order_id
)
INSERT INTO purchase_order_items (order_id, product_id, quantity, unit_price)
SELECT new_order.order_id, products.product_id, 7, products.unit_price
FROM new_order CROSS JOIN products WHERE products.sku = 'SKU-005';

-- Замовлення 6 та його позиція: RETURNING передає створений ключ.
WITH new_order AS (
    INSERT INTO purchase_orders (supplier_id, order_date, status)
    SELECT supplier_id, DATE '2026-11-06', 'Ordered' FROM suppliers WHERE email = 'supplier06@example.com'
    RETURNING order_id
)
INSERT INTO purchase_order_items (order_id, product_id, quantity, unit_price)
SELECT new_order.order_id, products.product_id, 8, products.unit_price
FROM new_order CROSS JOIN products WHERE products.sku = 'SKU-006';

-- Замовлення 7 та його позиція: RETURNING передає створений ключ.
WITH new_order AS (
    INSERT INTO purchase_orders (supplier_id, order_date, status)
    SELECT supplier_id, DATE '2026-11-07', 'Delivered' FROM suppliers WHERE email = 'supplier07@example.com'
    RETURNING order_id
)
INSERT INTO purchase_order_items (order_id, product_id, quantity, unit_price)
SELECT new_order.order_id, products.product_id, 9, products.unit_price
FROM new_order CROSS JOIN products WHERE products.sku = 'SKU-007';

-- Замовлення 8 та його позиція: RETURNING передає створений ключ.
WITH new_order AS (
    INSERT INTO purchase_orders (supplier_id, order_date, status)
    SELECT supplier_id, DATE '2026-11-08', 'Cancelled' FROM suppliers WHERE email = 'supplier08@example.com'
    RETURNING order_id
)
INSERT INTO purchase_order_items (order_id, product_id, quantity, unit_price)
SELECT new_order.order_id, products.product_id, 10, products.unit_price
FROM new_order CROSS JOIN products WHERE products.sku = 'SKU-008';

-- Замовлення 9 та його позиція: RETURNING передає створений ключ.
WITH new_order AS (
    INSERT INTO purchase_orders (supplier_id, order_date, status)
    SELECT supplier_id, DATE '2026-11-09', 'Draft' FROM suppliers WHERE email = 'supplier09@example.com'
    RETURNING order_id
)
INSERT INTO purchase_order_items (order_id, product_id, quantity, unit_price)
SELECT new_order.order_id, products.product_id, 11, products.unit_price
FROM new_order CROSS JOIN products WHERE products.sku = 'SKU-009';

-- Замовлення 10 та його позиція: RETURNING передає створений ключ.
WITH new_order AS (
    INSERT INTO purchase_orders (supplier_id, order_date, status)
    SELECT supplier_id, DATE '2026-11-10', 'Ordered' FROM suppliers WHERE email = 'supplier10@example.com'
    RETURNING order_id
)
INSERT INTO purchase_order_items (order_id, product_id, quantity, unit_price)
SELECT new_order.order_id, products.product_id, 12, products.unit_price
FROM new_order CROSS JOIN products WHERE products.sku = 'SKU-010';

-- Замовлення 11 та його позиція: RETURNING передає створений ключ.
WITH new_order AS (
    INSERT INTO purchase_orders (supplier_id, order_date, status)
    SELECT supplier_id, DATE '2026-11-11', 'Delivered' FROM suppliers WHERE email = 'supplier11@example.com'
    RETURNING order_id
)
INSERT INTO purchase_order_items (order_id, product_id, quantity, unit_price)
SELECT new_order.order_id, products.product_id, 13, products.unit_price
FROM new_order CROSS JOIN products WHERE products.sku = 'SKU-011';

-- Замовлення 12 та його позиція: RETURNING передає створений ключ.
WITH new_order AS (
    INSERT INTO purchase_orders (supplier_id, order_date, status)
    SELECT supplier_id, DATE '2026-11-12', 'Cancelled' FROM suppliers WHERE email = 'supplier12@example.com'
    RETURNING order_id
)
INSERT INTO purchase_order_items (order_id, product_id, quantity, unit_price)
SELECT new_order.order_id, products.product_id, 14, products.unit_price
FROM new_order CROSS JOIN products WHERE products.sku = 'SKU-012';

-- Замовлення 13 та його позиція: RETURNING передає створений ключ.
WITH new_order AS (
    INSERT INTO purchase_orders (supplier_id, order_date, status)
    SELECT supplier_id, DATE '2026-11-13', 'Draft' FROM suppliers WHERE email = 'supplier13@example.com'
    RETURNING order_id
)
INSERT INTO purchase_order_items (order_id, product_id, quantity, unit_price)
SELECT new_order.order_id, products.product_id, 15, products.unit_price
FROM new_order CROSS JOIN products WHERE products.sku = 'SKU-013';

-- Замовлення 14 та його позиція: RETURNING передає створений ключ.
WITH new_order AS (
    INSERT INTO purchase_orders (supplier_id, order_date, status)
    SELECT supplier_id, DATE '2026-11-14', 'Ordered' FROM suppliers WHERE email = 'supplier14@example.com'
    RETURNING order_id
)
INSERT INTO purchase_order_items (order_id, product_id, quantity, unit_price)
SELECT new_order.order_id, products.product_id, 16, products.unit_price
FROM new_order CROSS JOIN products WHERE products.sku = 'SKU-014';

-- Замовлення 15 та його позиція: RETURNING передає створений ключ.
WITH new_order AS (
    INSERT INTO purchase_orders (supplier_id, order_date, status)
    SELECT supplier_id, DATE '2026-11-15', 'Delivered' FROM suppliers WHERE email = 'supplier15@example.com'
    RETURNING order_id
)
INSERT INTO purchase_order_items (order_id, product_id, quantity, unit_price)
SELECT new_order.order_id, products.product_id, 17, products.unit_price
FROM new_order CROSS JOIN products WHERE products.sku = 'SKU-015';

-- Замовлення 16 та його позиція: RETURNING передає створений ключ.
WITH new_order AS (
    INSERT INTO purchase_orders (supplier_id, order_date, status)
    SELECT supplier_id, DATE '2026-11-16', 'Cancelled' FROM suppliers WHERE email = 'supplier16@example.com'
    RETURNING order_id
)
INSERT INTO purchase_order_items (order_id, product_id, quantity, unit_price)
SELECT new_order.order_id, products.product_id, 18, products.unit_price
FROM new_order CROSS JOIN products WHERE products.sku = 'SKU-016';

-- Замовлення 17 та його позиція: RETURNING передає створений ключ.
WITH new_order AS (
    INSERT INTO purchase_orders (supplier_id, order_date, status)
    SELECT supplier_id, DATE '2026-11-17', 'Draft' FROM suppliers WHERE email = 'supplier17@example.com'
    RETURNING order_id
)
INSERT INTO purchase_order_items (order_id, product_id, quantity, unit_price)
SELECT new_order.order_id, products.product_id, 19, products.unit_price
FROM new_order CROSS JOIN products WHERE products.sku = 'SKU-017';

-- Замовлення 18 та його позиція: RETURNING передає створений ключ.
WITH new_order AS (
    INSERT INTO purchase_orders (supplier_id, order_date, status)
    SELECT supplier_id, DATE '2026-11-18', 'Ordered' FROM suppliers WHERE email = 'supplier18@example.com'
    RETURNING order_id
)
INSERT INTO purchase_order_items (order_id, product_id, quantity, unit_price)
SELECT new_order.order_id, products.product_id, 20, products.unit_price
FROM new_order CROSS JOIN products WHERE products.sku = 'SKU-018';

-- Замовлення 19 та його позиція: RETURNING передає створений ключ.
WITH new_order AS (
    INSERT INTO purchase_orders (supplier_id, order_date, status)
    SELECT supplier_id, DATE '2026-11-19', 'Delivered' FROM suppliers WHERE email = 'supplier19@example.com'
    RETURNING order_id
)
INSERT INTO purchase_order_items (order_id, product_id, quantity, unit_price)
SELECT new_order.order_id, products.product_id, 21, products.unit_price
FROM new_order CROSS JOIN products WHERE products.sku = 'SKU-019';

-- Замовлення 20 та його позиція: RETURNING передає створений ключ.
WITH new_order AS (
    INSERT INTO purchase_orders (supplier_id, order_date, status)
    SELECT supplier_id, DATE '2026-11-20', 'Cancelled' FROM suppliers WHERE email = 'supplier20@example.com'
    RETURNING order_id
)
INSERT INTO purchase_order_items (order_id, product_id, quantity, unit_price)
SELECT new_order.order_id, products.product_id, 22, products.unit_price
FROM new_order CROSS JOIN products WHERE products.sku = 'SKU-020';

COMMIT;
