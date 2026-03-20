using AgoraIO.Media;

public static class AgoraTokenBuilder
{
    public static string BuildTokenWithUid(
        string appId,
        string appCertificate,
        string channelName,
        uint uid,
        uint expireTs)
    {
        var token = new AccessToken(appId, appCertificate, channelName, uid.ToString());
        token.addPrivilege(Privileges.kJoinChannel, expireTs);
        token.addPrivilege(Privileges.kPublishAudioStream, expireTs);
        return token.build();
    }
}
