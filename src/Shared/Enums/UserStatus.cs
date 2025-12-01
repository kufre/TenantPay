namespace Shared.Enums;

public enum UserStatus
{
  Pending = 0,
  Active,
  Modify,
  Deactivate = -1
}

public enum TransStatus
{
  Pending,
  Completed,
  Failed
}
