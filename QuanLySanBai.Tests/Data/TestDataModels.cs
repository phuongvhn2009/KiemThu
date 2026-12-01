namespace QuanLySanBai.Tests.Data;

public sealed record SearchSportCase(string SportName, string GhiChu);
public sealed record SearchAreaCase(string Keyword, bool ExpectHasData, string GhiChu);
public sealed record InvalidQueryCase(string QueryString, int ExpectedStatus, string GhiChu);
public sealed record SecurityInputCase(string Payload, string GhiChu);
public sealed record LoginInvalidCase(string LoginInput, string PasswordInput, string GhiChu);
public sealed record ProtectedRouteCase(string Path, string GhiChu);
