-- Add Email column to Students table
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Students' AND COLUMN_NAME = 'Email')
BEGIN
    ALTER TABLE Students ADD Email NVARCHAR(MAX) NULL;
    PRINT 'Email column added to Students table';
END
ELSE
BEGIN
    PRINT 'Email column already exists in Students table';
END 