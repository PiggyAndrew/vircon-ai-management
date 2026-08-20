namespace HkSzBim.Domain.Enums;

public enum TeamKind
{
    Hk = 0,
    Sz = 1
}

public enum ProjectStatus
{
    准备 = 0,
    建模 = 1,
    碰撞 = 2,
    竣工 = 3,
    交付 = 4
}

public enum TaskState
{
    Todo = 0,
    InProgress = 1,
    Review = 2,
    Done = 3,
    Blocked = 4
}

public enum DocType
{
    建筑图 = 0,
    结构图 = 1,
    机电图 = 2,
    规范 = 3,
    其他 = 4
}

public enum DocStatus
{
    已收 = 0,
    缺失 = 1,
    待确认 = 2
}

public enum PaymentStatus
{
    未收 = 0,
    已收 = 1,
    逾期 = 2
}
