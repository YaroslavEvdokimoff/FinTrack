using System;

namespace FinTrack.Storage;

public interface IEntity
{
    Guid Id { get; }
}
