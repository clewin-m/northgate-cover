CREATE TABLE Quotes (
    id TEXT PRIMARY KEY,
    insured_value_cents INTEGER NOT NULL CHECK(insured_value_cents BETWEEN 1000000 AND 200000000),
    annual_premium_cents INTEGER NOT NULL CHECK(annual_premium_cents >= 15000),
    payload TEXT NOT NULL
);
CREATE TABLE Policies (
    sequence INTEGER PRIMARY KEY AUTOINCREMENT,
    id TEXT NOT NULL UNIQUE,
    quote_id TEXT NOT NULL UNIQUE REFERENCES Quotes(id),
    payload TEXT NOT NULL
);
CREATE TABLE ReviewDecisions (
    quote_id TEXT PRIMARY KEY REFERENCES Quotes(id),
    payload TEXT NOT NULL
);
CREATE TABLE PolicyVersions (
    policy_id TEXT NOT NULL REFERENCES Policies(id),
    sequence INTEGER NOT NULL CHECK(sequence >= 1),
    insured_value_cents INTEGER NOT NULL,
    annual_premium_cents INTEGER NOT NULL,
    payload TEXT NOT NULL,
    PRIMARY KEY(policy_id, sequence)
);
CREATE TABLE PremiumMovements (
    id TEXT PRIMARY KEY,
    policy_id TEXT NOT NULL,
    version_sequence INTEGER NOT NULL,
    amount_cents INTEGER NOT NULL,
    recorded_at TEXT NOT NULL,
    actor TEXT NOT NULL CHECK(length(trim(actor)) > 0),
    reason TEXT NOT NULL CHECK(length(trim(reason)) > 0),
    payload TEXT NOT NULL,
    UNIQUE(policy_id, version_sequence),
    FOREIGN KEY(policy_id, version_sequence) REFERENCES PolicyVersions(policy_id, sequence)
);
CREATE TRIGGER policy_versions_no_update BEFORE UPDATE ON PolicyVersions BEGIN SELECT RAISE(ABORT, 'History is immutable.'); END;
CREATE TRIGGER policy_versions_no_delete BEFORE DELETE ON PolicyVersions BEGIN SELECT RAISE(ABORT, 'History is immutable.'); END;
CREATE TRIGGER movements_no_update BEFORE UPDATE ON PremiumMovements BEGIN SELECT RAISE(ABORT, 'History is immutable.'); END;
CREATE TRIGGER movements_no_delete BEFORE DELETE ON PremiumMovements BEGIN SELECT RAISE(ABORT, 'History is immutable.'); END;
CREATE TRIGGER reviews_no_update BEFORE UPDATE ON ReviewDecisions BEGIN SELECT RAISE(ABORT, 'History is immutable.'); END;
CREATE TRIGGER reviews_no_delete BEFORE DELETE ON ReviewDecisions BEGIN SELECT RAISE(ABORT, 'History is immutable.'); END;
