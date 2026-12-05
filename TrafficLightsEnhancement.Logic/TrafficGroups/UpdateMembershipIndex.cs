using System;
using System.Collections.Generic;

namespace TrafficLightsEnhancement.Logic.TrafficGroups;

// Rebuilt for a single update, never used as a cross-frame ECS cache.
public sealed class UpdateMembershipIndex<TGroup, TMember>
{
    private readonly Dictionary<TGroup, List<TMember>> _groups = new();
    private readonly List<List<TMember>> _lists = new();
    private int _usedLists;

    public void Clear()
    {
        _groups.Clear();
        for (int i = 0; i < _usedLists; i++) _lists[i].Clear();
        _usedLists = 0;
    }

    public void Add(TGroup group, TMember member)
    {
        if (!_groups.TryGetValue(group, out var members))
        {
            if (_usedLists == _lists.Count) _lists.Add(new List<TMember>());
            members = _lists[_usedLists++];
            _groups.Add(group, members);
        }
        members.Add(member);
    }

    public IReadOnlyList<TMember> GetMembers(TGroup group)
    {
        return _groups.TryGetValue(group, out var members)
            ? (IReadOnlyList<TMember>)members : Array.Empty<TMember>();
    }
}
