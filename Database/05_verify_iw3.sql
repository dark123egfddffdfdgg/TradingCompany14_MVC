-- Після початкового наповнення очікуємо 20,20,20,20,2,2.
SELECT 'suppliers' AS table_name, count(*) AS total FROM suppliers
UNION ALL SELECT 'products', count(*) FROM products
UNION ALL SELECT 'purchase_orders', count(*) FROM purchase_orders
UNION ALL SELECT 'purchase_order_items', count(*) FROM purchase_order_items
UNION ALL SELECT 'app_roles', count(*) FROM app_roles
UNION ALL SELECT 'app_users', count(*) FROM app_users;
