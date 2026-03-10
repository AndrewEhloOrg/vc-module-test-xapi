namespace AndrewEhloOrg.TestXapi.Core;

public static class ModuleConstants
{
    public static class Security
    {
        public static class Permissions
        {
            public const string Create = "test-xapi:create";
            public const string Read = "test-xapi:read";
            public const string Update = "test-xapi:update";
            public const string Delete = "test-xapi:delete";

            public static string[] AllPermissions { get; } =
            [
                Create,
                Read,
                Update,
                Delete,
            ];
        }
    }
}
