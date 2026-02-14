ALTER TABLE Members
	ADD CONSTRAINT ckhk_Members_Email UNIQUE (Email);