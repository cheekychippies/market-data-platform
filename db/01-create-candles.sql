CREATE TABLE candles (
    product_id text NOT NULL,
    start_minute timestamptz NOT NULL,
    open numeric NOT NULL,
    high numeric NOT NULL,
    low numeric NOT NULL,
    close numeric NOT NULL,
    PRIMARY KEY (product_id, start_minute)
);