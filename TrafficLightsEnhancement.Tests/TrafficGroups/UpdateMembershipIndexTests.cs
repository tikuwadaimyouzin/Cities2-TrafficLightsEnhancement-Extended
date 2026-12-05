using System;
using System.Linq;
using TrafficLightsEnhancement.Logic.TrafficGroups;
using Xunit;

namespace TrafficLightsEnhancement.Tests.TrafficGroups;

public class UpdateMembershipIndexTests
{
    [Fact]
    public void Matches_ordered_full_scan_after_reassignment_and_removal()
    {
        var index = new UpdateMembershipIndex<int, int>();
        var random = new Random(12);
        for (int frame = 0; frame < 100; frame++)
        {
            index.Clear();
            var entries = Enumerable.Range(0, random.Next(200)).Select(i => (group: random.Next(10), member: i)).ToArray();
            foreach (var e in entries) index.Add(e.group, e.member);
            for (int group = 0; group <= 10; group++)
                Assert.Equal(entries.Where(e => e.group == group).Select(e => e.member), index.GetMembers(group));
        }
        index.Clear();
        Assert.Empty(index.GetMembers(0));
    }

    [Fact]
    public void Steady_state_rebuild_and_lookup_allocate_nothing()
    {
        var index = new UpdateMembershipIndex<int, int>();
        void Update()
        {
            index.Clear();
            for (int i = 0; i < 100; i++) index.Add(i % 10, i);
            for (int group = 0; group < 10; group++) _ = index.GetMembers(group).Count;
        }
        for (int i = 0; i < 100; i++) Update();
        long before = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < 1000; i++) Update();
        Assert.Equal(0, GC.GetAllocatedBytesForCurrentThread() - before);
    }
}
