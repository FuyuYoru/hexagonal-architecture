namespace TeamPortal.Application.Common;

public enum FilterOperator
{
    Eq,
    Ne,
    Gt,
    Gte,
    Lt,
    Lte,
    In,
    Nin,
    Like
}

public class FilterCondition
{
    public required FilterOperator Operator { get; set; }
    public required object Value { get; set; }
}

public class FilterSet: Dictionary<string, FilterCondition> {};