// Zadanie 9: Pipeline Cake
// Pipeline: restore → rebuild → test → clean publish → publish

var target = Argument("target", "Default");
var configuration = Argument("configuration", "Release");

var solutionFile = "./ZtmCliSolution.sln";
var projectFile = "./src/ZtmCli/ZtmCli.csproj";
var testProject = "./tests/ZtmCli.Tests/ZtmCli.Tests.csproj";
var publishDir = "./publish";
var artifactsDir = "./artifacts";

//////////////////////////////////////////////////////////////////////
// TASKS
//////////////////////////////////////////////////////////////////////

Task("Clean")
    .Does(() =>
{
    CleanDirectory(publishDir);
    CleanDirectory(artifactsDir);
    Information("Cleaned publish and artifacts directories");
});

Task("Restore")
    .IsDependentOn("Clean")
    .Does(() =>
{
    DotNetRestore(solutionFile);
    Information("NuGet packages restored");
});

Task("Rebuild")
    .IsDependentOn("Restore")
    .Does(() =>
{
    DotNetClean(solutionFile, new DotNetCleanSettings
    {
        Configuration = configuration
    });
    
    DotNetBuild(solutionFile, new DotNetBuildSettings
    {
        Configuration = configuration,
        NoRestore = true
    });
    
    Information($"Solution rebuilt in {configuration} configuration");
});

Task("Test")
    .IsDependentOn("Rebuild")
    .Does(() =>
{
    var testSettings = new DotNetTestSettings
    {
        Configuration = configuration,
        NoBuild = true,
        NoRestore = true,
        Verbosity = DotNetVerbosity.Normal
    };
    
    DotNetTest(testProject, testSettings);
    Information("All tests passed!");
});

Task("Clean-Publish")
    .IsDependentOn("Test")
    .Does(() =>
{
    if (DirectoryExists(publishDir))
    {
        CleanDirectory(publishDir);
        Information("Publish directory cleaned");
    }
    else
    {
        CreateDirectory(publishDir);
        Information("Publish directory created");
    }
});

Task("Publish")
    .IsDependentOn("Clean-Publish")
    .Does(() =>
{
    var publishSettings = new DotNetPublishSettings
    {
        Configuration = configuration,
        OutputDirectory = publishDir,
        NoBuild = false,
        NoRestore = false
    };
    
    DotNetPublish(projectFile, publishSettings);
    Information($"Application published to {publishDir}");
    
    // Pakowanie jako narzędzie .NET
    DotNetPack(projectFile, new DotNetPackSettings
    {
        Configuration = configuration,
        OutputDirectory = artifactsDir,
        NoBuild = true,
        NoRestore = true
    });
    
    Information($"NuGet package created in {artifactsDir}");
});

Task("Package")
    .IsDependentOn("Publish")
    .Does(() =>
{
    Information("Creating deployment package...");
    
    var files = GetFiles($"{publishDir}/**/*");
    Information($"Package contains {files.Count} files");
    
    Information("✓ Build pipeline completed successfully!");
    Information($"  - Configuration: {configuration}");
    Information($"  - Published to: {publishDir}");
    Information($"  - Package in: {artifactsDir}");
});

Task("Install")
    .IsDependentOn("Package")
    .Does(() =>
{
    Information("Installing ZtmCli as global tool...");
    
    var nupkgFiles = GetFiles($"{artifactsDir}/*.nupkg");
    
    if (nupkgFiles.Count == 0)
    {
        throw new Exception("No NuGet package found in artifacts directory");
    }
    
    var nupkgFile = nupkgFiles.First();
    
    // Odinstaluj starą wersję jeśli istnieje
    try
    {
        StartProcess("dotnet", new ProcessSettings
        {
            Arguments = "tool uninstall -g ZtmCli"
        });
        Information("Previous version uninstalled");
    }
    catch
    {
        Information("No previous version to uninstall");
    }
    
    // Zainstaluj nową wersję
    var installArgs = $"tool install -g ZtmCli --add-source {MakeAbsolute(Directory(artifactsDir))}";
    
    var exitCode = StartProcess("dotnet", new ProcessSettings
    {
        Arguments = installArgs
    });
    
    if (exitCode == 0)
    {
        Information("✓ ZtmCli installed successfully!");
        Information("  Usage: ztmcli --stop <ID> --url <JSON_URL>");
        Information("  Example: ztmcli --stop 2019 --url https://ckan.multimediagdansk.pl/dataset/.../departures.json");
    }
    else
    {
        throw new Exception("Installation failed");
    }
});

Task("Default")
    .IsDependentOn("Publish");

Task("Full")
    .IsDependentOn("Package");

Task("CI")
    .IsDependentOn("Install");

//////////////////////////////////////////////////////////////////////
// EXECUTION
//////////////////////////////////////////////////////////////////////

RunTarget(target);
