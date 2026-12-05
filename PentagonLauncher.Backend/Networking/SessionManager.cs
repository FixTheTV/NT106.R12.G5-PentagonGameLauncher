using System;
using System.Collections.Concurrent;

namespace PentagonLauncher.Backend.Networking
{
    public class SessionManager
    {
        private readonly object _sessionLock = new();
        // Tất cả các kết nối TCP vật lý đang mở
        public ConcurrentDictionary<Guid, ClientPeer> ConnectedPeers { get; } = new();

        // Danh sách tài khoản đang Online (UserId -> ClientPeer)
        public ConcurrentDictionary<int, ClientPeer> ActiveClients { get; } = new();

        public void AddPeer(ClientPeer peer)
        {
            ConnectedPeers.TryAdd(peer.ConnectionId, peer);
        }

        // Claim the account and update the peer together so concurrent logins cannot both succeed.
        public bool TryAuthenticatePeer(ClientPeer peer, int userId, string username)
        {
            lock (_sessionLock)
            {
                if (peer.State != ClientState.Connected || peer.UserId.HasValue ||
                    !ActiveClients.TryAdd(userId, peer))
                    return false;

                peer.UserId = userId;
                peer.Username = username;
                peer.State = ClientState.Authenticated;
                return true;
            }
        }

        // Khi người dùng đăng xuất (Logout)
        public void LogoutPeer(ClientPeer peer)
        {
            lock (_sessionLock)
            {
                if (peer.UserId is int userId)
                    ActiveClients.TryRemove(new KeyValuePair<int, ClientPeer>(userId, peer));

                peer.UserId = null;
                peer.OtpPermissions.Clear();
                peer.Username = null;
                if (peer.State != ClientState.Disconnected) peer.State = ClientState.Connected;
            }
        }

        // Khi người dùng mất kết nối hoàn toàn
        public void RemoveDisconnectedPeer(ClientPeer peer)
        {
            peer.Disconnect();
            LogoutPeer(peer);
            ConnectedPeers.TryRemove(peer.ConnectionId, out _);
        }
    }
}
