using EspiMoon.API.Dto.Group;
using EspiMoon.WebAPI.SignalR.Utils;
using Microsoft.AspNetCore.SignalR.Client;

namespace EspiMoon.WebAPI.SignalR;

public partial class ApiController
{
    public async Task GroupBanUser(GroupPairDto dto, string reason)
    {
        CheckConnection();
        await BroadcastAsync(h => h.SendAsync(nameof(GroupBanUser), dto, reason));
    }

    public async Task GroupChangeGroupPermissionState(GroupPermissionDto dto)
    {
        CheckConnection();
        await BroadcastAsync(h => h.SendAsync(nameof(GroupChangeGroupPermissionState), dto));
    }

    public async Task GroupChangeIndividualPermissionState(GroupPairUserPermissionDto dto)
    {
        CheckConnection();
        await SetBulkPermissions(new(new(StringComparer.Ordinal),
            new(StringComparer.Ordinal) {
                { dto.Group.GID, dto.GroupPairPermissions }
            })).ConfigureAwait(false);
    }

    public async Task GroupChangeOwnership(GroupPairDto groupPair)
    {
        CheckConnection();
        await BroadcastAsync(h => h.SendAsync(nameof(GroupChangeOwnership), groupPair));
    }

    public async Task<bool> GroupChangePassword(GroupPasswordDto groupPassword)
    {
        CheckConnection();
        return await InvokeAnyBoolAsync(h => h.InvokeAsync<bool>(nameof(GroupChangePassword), groupPassword));
    }

    public async Task GroupClear(GroupDto group)
    {
        CheckConnection();
        await BroadcastAsync(h => h.SendAsync(nameof(GroupClear), group));
    }

    public async Task<GroupJoinDto> GroupCreate()
    {
        CheckConnection();
        return await InvokeFirstAsync<GroupJoinDto>(h => h.InvokeAsync<GroupJoinDto>(nameof(GroupCreate)));
    }

    public async Task<List<string>> GroupCreateTempInvite(GroupDto group, int amount)
    {
        CheckConnection();
        return await InvokeConcatAsync<string>(h => h.InvokeAsync<List<string>>(nameof(GroupCreateTempInvite), group, amount));
    }

    public async Task GroupDelete(GroupDto group)
    {
        CheckConnection();
        await BroadcastAsync(h => h.SendAsync(nameof(GroupDelete), group));
    }

    public async Task<List<BannedGroupUserDto>> GroupGetBannedUsers(GroupDto group)
    {
        CheckConnection();
        return await InvokeConcatAsync<BannedGroupUserDto>(h => h.InvokeAsync<List<BannedGroupUserDto>>(nameof(GroupGetBannedUsers), group));
    }

    public async Task<GroupJoinInfoDto> GroupJoin(GroupPasswordDto passwordedGroup)
    {
        CheckConnection();
        return await InvokeFirstAsync<GroupJoinInfoDto>(h => h.InvokeAsync<GroupJoinInfoDto>(nameof(GroupJoin), passwordedGroup));
    }

    public async Task<bool> GroupJoinFinalize(GroupJoinDto passwordedGroup)
    {
        CheckConnection();
        return await InvokeAnyBoolAsync(h => h.InvokeAsync<bool>(nameof(GroupJoinFinalize), passwordedGroup));
    }

    public async Task GroupLeave(GroupDto group)
    {
        CheckConnection();
        await BroadcastAsync(h => h.SendAsync(nameof(GroupLeave), group));
    }

    public async Task GroupRemoveUser(GroupPairDto groupPair)
    {
        CheckConnection();
        await BroadcastAsync(h => h.SendAsync(nameof(GroupRemoveUser), groupPair));
    }

    public async Task GroupSetUserInfo(GroupPairUserInfoDto groupPair)
    {
        CheckConnection();
        await BroadcastAsync(h => h.SendAsync(nameof(GroupSetUserInfo), groupPair));
    }

    public async Task<int> GroupPrune(GroupDto group, int days, bool execute)
    {
        CheckConnection();
        return await InvokeSumAsync(h => h.InvokeAsync<int>(nameof(GroupPrune), group, days, execute));
    }

    public async Task<List<GroupFullInfoDto>> GroupsGetAll()
    {
        CheckConnection();
        return await InvokeConcatAsync<GroupFullInfoDto>(h => h.InvokeAsync<List<GroupFullInfoDto>>(nameof(GroupsGetAll)));
    }

    public async Task GroupUnbanUser(GroupPairDto groupPair)
    {
        CheckConnection();
        await BroadcastAsync(h => h.SendAsync(nameof(GroupUnbanUser), groupPair));
    }

    private void CheckConnection()
    {
        if (ServerState is not (ServerState.Connected or ServerState.Connecting or ServerState.Reconnecting)) throw new InvalidDataException("Not connected");
    }
}