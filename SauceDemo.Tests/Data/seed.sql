CREATE TABLE IF NOT EXISTS LoginCases (
    Id        INTEGER PRIMARY KEY AUTOINCREMENT,
    Username  TEXT    NOT NULL,
    Password  TEXT    NOT NULL,
    ThanhCong INTEGER NOT NULL CHECK (ThanhCong IN (0, 1)),
    GhiChu    TEXT    NOT NULL,
    IsActive  INTEGER NOT NULL DEFAULT 1 CHECK (IsActive IN (0, 1))
);

CREATE TABLE IF NOT EXISTS CheckoutErrorCases (
    Id            INTEGER PRIMARY KEY AUTOINCREMENT,
    FirstName     TEXT    NOT NULL,
    LastName      TEXT    NOT NULL,
    PostalCode    TEXT    NOT NULL,
    ExpectedError TEXT    NOT NULL,
    GhiChu        TEXT    NOT NULL,
    IsActive      INTEGER NOT NULL DEFAULT 1 CHECK (IsActive IN (0, 1))
);

INSERT INTO LoginCases (Username, Password, ThanhCong, GhiChu)
SELECT 'standard_user', 'secret_sauce', 1, 'Dang nhap hop le'
WHERE NOT EXISTS (SELECT 1 FROM LoginCases);

INSERT INTO LoginCases (Username, Password, ThanhCong, GhiChu)
SELECT 'performance_glitch_user', 'secret_sauce', 1, 'Tai khoan phan hoi cham'
WHERE (SELECT COUNT(*) FROM LoginCases) = 1;

INSERT INTO LoginCases (Username, Password, ThanhCong, GhiChu)
SELECT 'locked_out_user', 'secret_sauce', 0, 'Tai khoan bi khoa'
WHERE (SELECT COUNT(*) FROM LoginCases) = 2;

INSERT INTO LoginCases (Username, Password, ThanhCong, GhiChu)
SELECT 'standard_user', 'wrong_password', 0, 'Sai mat khau'
WHERE (SELECT COUNT(*) FROM LoginCases) = 3;

INSERT INTO LoginCases (Username, Password, ThanhCong, GhiChu)
SELECT '', 'secret_sauce', 0, 'Bien: bo trong username'
WHERE (SELECT COUNT(*) FROM LoginCases) = 4;

INSERT INTO LoginCases (Username, Password, ThanhCong, GhiChu)
SELECT 'standard_user', '', 0, 'Bien: bo trong password'
WHERE (SELECT COUNT(*) FROM LoginCases) = 5;

INSERT INTO LoginCases (Username, Password, ThanhCong, GhiChu)
SELECT ' standard_user ', 'secret_sauce', 0, 'Bien: username co khoang trang thua'
WHERE (SELECT COUNT(*) FROM LoginCases) = 6;

INSERT INTO LoginCases (Username, Password, ThanhCong, GhiChu)
SELECT ''' OR 1=1 --', 'secret_sauce', 0, 'Bien: ky tu dac biet SQL injection'
WHERE (SELECT COUNT(*) FROM LoginCases) = 7;

INSERT INTO LoginCases (Username, Password, ThanhCong, GhiChu)
SELECT 'standard_user',
       'xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx',
       0,
       'Bien: mat khau dai 256 ky tu'
WHERE (SELECT COUNT(*) FROM LoginCases) = 8;

INSERT INTO CheckoutErrorCases (FirstName, LastName, PostalCode, ExpectedError, GhiChu)
SELECT '', 'Doe', '70000', 'Error: First Name is required', 'Bo trong First Name khi checkout'
WHERE NOT EXISTS (SELECT 1 FROM CheckoutErrorCases);

INSERT INTO CheckoutErrorCases (FirstName, LastName, PostalCode, ExpectedError, GhiChu)
SELECT 'John', '', '70000', 'Error: Last Name is required', 'Bo trong Last Name khi checkout'
WHERE (SELECT COUNT(*) FROM CheckoutErrorCases) = 1;

INSERT INTO CheckoutErrorCases (FirstName, LastName, PostalCode, ExpectedError, GhiChu)
SELECT 'John', 'Doe', '', 'Error: Postal Code is required', 'Bo trong Postal Code khi checkout'
WHERE (SELECT COUNT(*) FROM CheckoutErrorCases) = 2;
