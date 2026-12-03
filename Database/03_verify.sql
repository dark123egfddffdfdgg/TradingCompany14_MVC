-- Кількість рядків має бути не менше 20 для кожної таблиці.
SELECT 'suppliers' AS table_name, COUNT(*) FROM suppliers
UNION ALL SELECT 'products', COUNT(*) FROM products
UNION ALL SELECT 'purchase_orders', COUNT(*) FROM purchase_orders
UNION ALL SELECT 'purchase_order_items', COUNT(*) FROM purchase_order_items;
-- Приклад JOIN: замовлення, постачальник і товари.
SELECT o.order_id, s.name AS supplier, o.order_date, o.status,
       p.name AS product, i.quantity, i.unit_price, i.quantity * i.unit_price AS total
FROM purchase_orders o
JOIN suppliers s ON s.supplier_id = o.supplier_id
JOIN purchase_order_items i ON i.order_id = o.order_id
JOIN products p ON p.product_id = i.product_id
ORDER BY o.order_id;
