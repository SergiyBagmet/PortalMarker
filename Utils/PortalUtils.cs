public static class PortalUtils
{
    public static bool IsConnected(TeleportWorld portal)
    {
        var nview = portal.GetComponent<ZNetView>();

        if (nview?.GetZDO() == null)
            return false;

        return nview.GetZDO()
            .GetConnectionZDOID(ZDOExtraData.ConnectionType.Portal)
            != ZDOID.None;
    }
}