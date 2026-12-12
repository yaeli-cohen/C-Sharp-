namespace DalApi;
<<<<<<< HEAD

=======
>>>>>>> d6864fa79f7660e15890b2449e5de72885dd60fc
using static DalApi.DalConfig;
using System.Reflection;

public static class Factory
{
    public static IDal Get
    {
        get
        {
            string dalType = s_dalName ?? throw new DalConfigException($"DAL name is not extracted from the configuration");
            string dal = s_dalPackages[dalType] ?? throw new DalConfigException($"Package for {dalType} is not found in packages list in dal-config.xml");

<<<<<<< HEAD
            try
            { Assembly.Load(dal ?? throw new DalConfigException($"Package {dal} is null")); }
            catch (Exception ex)
            { throw new DalConfigException($"Failed to load {dal}.dll package", ex); }
=======
            try { Assembly.Load(dal ?? throw new DalConfigException($"Package {dal} is null")); }
            catch (Exception ex) { throw new DalConfigException($"Failed to load {dal}.dll package", ex); }
>>>>>>> d6864fa79f7660e15890b2449e5de72885dd60fc

            Type type = Type.GetType($"Dal.{dal}, {dal}") ??
                throw new DalConfigException($"Class Dal.{dal} was not found in {dal}.dll");

            return type.GetProperty("Instance", BindingFlags.Public | BindingFlags.Static)?.GetValue(null) as IDal ??
                throw new DalConfigException($"Class {dal} is not a singleton or wrong property name for Instance");
        }
    }
}
<<<<<<< HEAD

=======
>>>>>>> d6864fa79f7660e15890b2449e5de72885dd60fc
