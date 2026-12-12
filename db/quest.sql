SELECT o.id AS order_id,
	c.first_name,
	c.last_name,
	COUNT(ino.id) AS number_of_items,
	COALESCE(SUM(ino.quantity * ino.single_price),0) AS total_price
FROM orders o
JOIN customer c ON o.customer_id=c.id
LEFT JOIN items_in_order ino ON o.id=ino.order_id
GROUP BY o.id, c.first_name, c.last_name
ORDER BY o.id;

SELECT i.id AS item_id,
	i.name AS item_name,
	cat.name AS CATEGORY,
	SUM(ino.quantity) AS total_sold
FROM items_in_order ino
JOIN item i ON ino.item_id=i.id
JOIN category cat ON i.category_id=cat.id
GROUP BY i.id, i.name, cat.name
ORDER BY total_sold DESC
LIMIT 5;

CREATE OR REPLACE FUNCTION lower_stock_items()
RETURNS TRIGGER AS $$
DECLARE
	current_stock INT;
BEGIN
	SELECT stock INTO current_stock
	FROM ITEM
	WHERE id = NEW.item_id
	FOR UPDATE;

	IF current_stock IS NULL THEN
		RAISE EXCEPTION 'Item with id % does not exist.', NEW.item_id;
	END IF;

	IF current_stock < NEW.quantity THEN
		RAISE EXCEPTION 'Not enough items in stock: %, wanted: %', current_stock, NEW.quantity;
	END IF;

	UPDATE ITEM
	SET stock = stock - NEW.quantity
	WHERE id = NEW.item_id;

	RETURN NEW;
END;
$$ LANGUAGE plpgsql;

DROP TRIGGER IF EXISTS lower_stock_after_insert ON ITEMS_IN_ORDER;

CREATE TRIGGER lower_stock_after_insert
BEFORE INSERT ON ITEMS_IN_ORDER
FOR EACH ROW
EXECUTE FUNCTION lower_stock_items();

CREATE OR REPLACE FUNCTION total_bill_customer(c_customer_id INT)
RETURNS NUMERIC(10, 2) AS $$
DECLARE
	total_cost NUMERIC(10, 2);
BEGIN
	SELECT COALESCE(SUM(imo.quantity * imo.single_price), 0.00)
	INTO total_cost
	FROM ORDERS o
	JOIN ITEMS_IN_ORDER imo ON o.id = imo.order_id
	WHERE o.customer_id = c_customer_id
	  AND o.status <> 'Canceled';

	RETURN total_cost;
END;
$$ LANGUAGE plpgsql;

EXPLAIN ANALYZE
SELECT *
FROM orders
WHERE EXTRACT(YEAR FROM date_of_purchase) = 2025;

CREATE INDEX IF NOT EXISTS idx_orders_date_of_purchase ON orders(date_of_purchase);

EXPLAIN ANALYZE
SELECT *
FROM orders
WHERE date_of_purchase >= '2025-01-01 00:00:00'
	AND date_of_purchase <= '2026-01-01 00:00:00';
--Brže je od EXTRACT jer pomoću indeksa baza odma može vidjeti narudzbe iz 2025 
--dok kod EXTRACT treba proci kroz sve retke

EXPLAIN ANALYZE
SELECT i.name,
       (SELECT COUNT(*)
        FROM items_in_order s
        WHERE s.item_id = i.id) AS broj_prodaja
FROM item i
ORDER BY broj_prodaja DESC;

CREATE INDEX idx_items_in_order_item_id ON items_in_order(item_id);
ANALYZE items_in_order;

EXPLAIN ANALYZE
SELECT i.name,
       COUNT(s.id) AS broj_prodaja
FROM item i
LEFT JOIN items_in_order s ON s.item_id = i.id
GROUP BY i.id, i.name
ORDER BY broj_prodaja DESC;
--brža je jer sve prodaje prebroji odjednom umjesto da
--posebno broji svaki item

