CREATE TABLE PolicyNumberCounters (
    name TEXT PRIMARY KEY,
    value INTEGER NOT NULL CHECK(value >= 0)
);
INSERT INTO PolicyNumberCounters (name, value)
VALUES ('policy', COALESCE((SELECT seq FROM sqlite_sequence WHERE name='Policies'), 0));
