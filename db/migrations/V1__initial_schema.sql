CREATE TABLE users (
    user_id SERIAL PRIMARY KEY,
    user_name VARCHAR(100) NOT NULL,
    email VARCHAR(255) NOT NULL UNIQUE,
    role VARCHAR(20) NOT NULL DEFAULT 'Customer',
    password_hash VARCHAR(255) NOT NULL DEFAULT ''
);

CREATE TABLE products (
    product_id SERIAL PRIMARY KEY,
    product_name VARCHAR(200) NOT NULL,
    product_price NUMERIC(18, 2) NOT NULL,
    product_stock INT NOT NULL CHECK (product_stock >= 0),
    sale_start_utc TIMESTAMPTZ NOT NULL,
    sale_end_utc TIMESTAMPTZ NOT NULL
);

CREATE TABLE orders (
    order_id SERIAL PRIMARY KEY,
    user_id INT NOT NULL REFERENCES users(user_id),
    product_id INT NOT NULL REFERENCES products(product_id),
    quantity INT NOT NULL DEFAULT 1,
    status VARCHAR(20) NOT NULL,
    idempotency_key VARCHAR(100) NOT NULL UNIQUE,
    created_at_utc TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    expires_at_utc TIMESTAMPTZ NOT NULL
);

CREATE TABLE payments (
    payment_id SERIAL PRIMARY KEY,
    order_id INT NOT NULL REFERENCES orders(order_id),
    user_id INT NOT NULL REFERENCES users(user_id),
    amount NUMERIC(18, 2) NOT NULL,
    status VARCHAR(20) NOT NULL,
    created_at_utc TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

CREATE TABLE outbox_messages (
    id BIGSERIAL PRIMARY KEY,
    event_type VARCHAR(100) NOT NULL,
    payload_json JSONB NOT NULL,
    created_at_utc TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    processed_at_utc TIMESTAMPTZ NULL
);

-- Partial B-tree index: only indexes unprocessed rows for the Go worker
CREATE INDEX idx_outbox_unprocessed
    ON outbox_messages (id ASC)
    WHERE processed_at_utc IS NULL;

-- Index for the Go hold-expiration reclaimer
CREATE INDEX idx_orders_reserved_expiry
    ON orders (expires_at_utc)
    WHERE status = 'Reserved';