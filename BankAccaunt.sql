create table BankAccaunt(
	id	SERIAL PRIMARY KEY,
	fullname	VARCHAR(150) NOT NULL,
	birthdate	DATE NOT NULL,
	email	VARCHAR(100) UNIQUE,
	phone	VARCHAR(20) UNIQUE,
	address	VARCHAR(250),
	accountnumber	VARCHAR(20) UNIQUE,
	accounttype	VARCHAR(50),
	balance	DECIMAL(12,2),
	branch	VARCHAR(100),
	createdAt	TIMESTAMP DEFAULT NOW(),
	updatedat	TIMESTAMP
);