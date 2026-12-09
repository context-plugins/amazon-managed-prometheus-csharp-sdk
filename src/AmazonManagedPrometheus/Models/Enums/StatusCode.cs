using System;
using System.Text.Json.Serialization;
using AmazonManagedPrometheus.Core.Enum;

namespace AmazonManagedPrometheus.Models.Enums;

/// <summary>
/// The status code of the anomaly detector.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusCode>))]
public sealed class StatusCode : OpenStringEnum<StatusCode>
{
    private StatusCode(string value) : base(value)
    {
    }

    public static readonly StatusCode Creating = new("CREATING");

    public static readonly StatusCode Active = new("ACTIVE");

    public static readonly StatusCode Updating = new("UPDATING");

    public static readonly StatusCode Deleting = new("DELETING");

    public static readonly StatusCode CreationFailed = new("CREATION_FAILED");

    public static readonly StatusCode UpdateFailed = new("UPDATE_FAILED");

    public static readonly StatusCode DeletionFailed = new("DELETION_FAILED");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onActive,
        Func<TResult> onUpdating,
        Func<TResult> onDeleting,
        Func<TResult> onCreationFailed,
        Func<TResult> onUpdateFailed,
        Func<TResult> onDeletionFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Active => onActive(),
            _ when this == Updating => onUpdating(),
            _ when this == Deleting => onDeleting(),
            _ when this == CreationFailed => onCreationFailed(),
            _ when this == UpdateFailed => onUpdateFailed(),
            _ when this == DeletionFailed => onDeletionFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onActive,
        Action onUpdating,
        Action onDeleting,
        Action onCreationFailed,
        Action onUpdateFailed,
        Action onDeletionFailed,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Active) onActive();
        else if (this == Updating) onUpdating();
        else if (this == Deleting) onDeleting();
        else if (this == CreationFailed) onCreationFailed();
        else if (this == UpdateFailed) onUpdateFailed();
        else if (this == DeletionFailed) onDeletionFailed();
        else otherwise(Value);
    }
}
