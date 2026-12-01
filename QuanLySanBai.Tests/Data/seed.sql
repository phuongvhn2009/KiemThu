-- Du lieu kiem thu QuanLySanBai (KHONG CHUA MAT KHAU THAT)

CREATE TABLE IF NOT EXISTS SearchSportCases (
    Id        INTEGER PRIMARY KEY AUTOINCREMENT,
    SportName TEXT    NOT NULL,
    GhiChu    TEXT    NOT NULL,
    IsActive  INTEGER NOT NULL DEFAULT 1 CHECK (IsActive IN (0, 1))
);

CREATE TABLE IF NOT EXISTS SearchAreaCases (
    Id            INTEGER PRIMARY KEY AUTOINCREMENT,
    Keyword       TEXT    NOT NULL,
    ExpectHasData INTEGER NOT NULL CHECK (ExpectHasData IN (0, 1)),
    GhiChu        TEXT    NOT NULL,
    IsActive      INTEGER NOT NULL DEFAULT 1 CHECK (IsActive IN (0, 1))
);

CREATE TABLE IF NOT EXISTS InvalidQueryCases (
    Id             INTEGER PRIMARY KEY AUTOINCREMENT,
    QueryString    TEXT    NOT NULL,
    ExpectedStatus INTEGER NOT NULL,
    GhiChu         TEXT    NOT NULL,
    IsActive       INTEGER NOT NULL DEFAULT 1 CHECK (IsActive IN (0, 1))
);

CREATE TABLE IF NOT EXISTS SecurityInputCases (
    Id        INTEGER PRIMARY KEY AUTOINCREMENT,
    Payload   TEXT    NOT NULL,
    GhiChu    TEXT    NOT NULL,
    IsActive  INTEGER NOT NULL DEFAULT 1 CHECK (IsActive IN (0, 1))
);

CREATE TABLE IF NOT EXISTS LoginInvalidCases (
    Id            INTEGER PRIMARY KEY AUTOINCREMENT,
    LoginInput    TEXT    NOT NULL,
    PasswordInput TEXT    NOT NULL,
    GhiChu        TEXT    NOT NULL,
    IsActive      INTEGER NOT NULL DEFAULT 1 CHECK (IsActive IN (0, 1))
);

CREATE TABLE IF NOT EXISTS ProtectedRouteCases (
    Id       INTEGER PRIMARY KEY AUTOINCREMENT,
    Path     TEXT    NOT NULL,
    GhiChu   TEXT    NOT NULL,
    IsActive INTEGER NOT NULL DEFAULT 1 CHECK (IsActive IN (0, 1))
);

INSERT INTO SearchSportCases (SportName, GhiChu)
SELECT 'Bóng đá', 'Loc san theo mon Bong da'
WHERE NOT EXISTS (SELECT 1 FROM SearchSportCases);

INSERT INTO SearchSportCases (SportName, GhiChu)
SELECT 'Cầu lông', 'Loc san theo mon Cau long'
WHERE (SELECT COUNT(*) FROM SearchSportCases) = 1;

INSERT INTO SearchSportCases (SportName, GhiChu)
SELECT 'Tennis', 'Loc san theo mon Tennis'
WHERE (SELECT COUNT(*) FROM SearchSportCases) = 2;

INSERT INTO SearchAreaCases (Keyword, ExpectHasData, GhiChu)
SELECT 'Thủ Đức', 1, 'Loc khu vuc co san'
WHERE NOT EXISTS (SELECT 1 FROM SearchAreaCases);

INSERT INTO SearchAreaCases (Keyword, ExpectHasData, GhiChu)
SELECT 'KhongTonTaiXYZ999', 0, 'Loc khu vuc khong co san'
WHERE (SELECT COUNT(*) FROM SearchAreaCases) = 1;

INSERT INTO InvalidQueryCases (QueryString, ExpectedStatus, GhiChu)
SELECT '?page=0', 400, 'Bien page = 0'
WHERE NOT EXISTS (SELECT 1 FROM InvalidQueryCases);

INSERT INTO InvalidQueryCases (QueryString, ExpectedStatus, GhiChu)
SELECT '?page=10001', 400, 'Bien page = 10001'
WHERE (SELECT COUNT(*) FROM InvalidQueryCases) = 1;

INSERT INTO InvalidQueryCases (QueryString, ExpectedStatus, GhiChu)
SELECT '?sportId=abc', 400, 'Tham so sportId khong phai so'
WHERE (SELECT COUNT(*) FROM InvalidQueryCases) = 2;

INSERT INTO SecurityInputCases (Payload, GhiChu)
SELECT ''' OR 1=1 --', 'Chuoi SQL injection o khu vuc'
WHERE NOT EXISTS (SELECT 1 FROM SecurityInputCases);

INSERT INTO SecurityInputCases (Payload, GhiChu)
SELECT '<script>alert(1)</script>', 'Chuoi XSS o khu vuc'
WHERE (SELECT COUNT(*) FROM SecurityInputCases) = 1;

INSERT INTO LoginInvalidCases (LoginInput, PasswordInput, GhiChu)
SELECT '0991111103', 'SaiMatKhau_Test_999!', 'Dung SDT sai mat khau'
WHERE NOT EXISTS (SELECT 1 FROM LoginInvalidCases);

INSERT INTO LoginInvalidCases (LoginInput, PasswordInput, GhiChu)
SELECT '0999999999', 'MatKhauBatKy_123!', 'Tai khoan khong ton tai'
WHERE (SELECT COUNT(*) FROM LoginInvalidCases) = 1;

INSERT INTO LoginInvalidCases (LoginInput, PasswordInput, GhiChu)
SELECT ''' OR 1=1 --', 'MatKhauBatKy_123!', 'Chuoi SQL injection dang nhap'
WHERE (SELECT COUNT(*) FROM LoginInvalidCases) = 2;

INSERT INTO ProtectedRouteCases (Path, GhiChu)
SELECT '/Bookings', 'Trang Don cua toi yeu cau dang nhap'
WHERE NOT EXISTS (SELECT 1 FROM ProtectedRouteCases);

INSERT INTO ProtectedRouteCases (Path, GhiChu)
SELECT '/Wallet', 'Trang Vi yeu cau dang nhap'
WHERE (SELECT COUNT(*) FROM ProtectedRouteCases) = 1;

INSERT INTO ProtectedRouteCases (Path, GhiChu)
SELECT '/Account/Profile', 'Trang Ho so yeu cau dang nhap'
WHERE (SELECT COUNT(*) FROM ProtectedRouteCases) = 2;

INSERT INTO ProtectedRouteCases (Path, GhiChu)
SELECT '/Admin', 'Trang Quan tri yeu cau dang nhap'
WHERE (SELECT COUNT(*) FROM ProtectedRouteCases) = 3;
