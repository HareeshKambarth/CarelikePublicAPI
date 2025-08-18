#Credit to http://geekswithblogs.net/QuandaryPhase/archive/2013/02/24/create-iis-app-pool-and-site-with-windows-powershell.aspx
#Credit to https://aws.amazon.com/premiumsupport/knowledge-center/powershell-cmdlet-errors-codedeploy/
#Credit to https://forums.aws.amazon.com/message.jspa?messageID=593820
Import-Module WebAdministration

# Define global variables. $errvar will be used to store error messages upon command failures. This variable will be used to output the error message to a log file.
$errvar
$iisAppPoolName = "CarelikePublicApiPool"
$iisAppPoolDotNetVersion = "v4.0"
$iisAppName = "CarelikePublicApi"
$directoryPath = "C:\Websites\CareLikePublicApi"

TRY
{

	#############################################
	# am I running in 32 bit shell?
	#############################################
	if ($pshome -like "*syswow64*") {
 
	  Write-Warning "Restarting script under 64 bit powershell"
 
	  # relaunch this script under 64 bit shell
	  & (join-path ($pshome -replace "syswow64", "sysnative") powershell.exe) -file `
		(join-path $psscriptroot $myinvocation.mycommand) @args
 
	  # exit 32 bit script
	  exit
	}

	# Check if folder exists and create if not
	New-Item -ItemType Directory -Force -Path $directoryPath

	write-host "Folder ready"

	#check if the app pool exists
	if (!(Test-Path IIS:\AppPools\$iisAppPoolName -pathType container))
	{
		#create the app pool
		$appPool = New-WebAppPool -Name $iisAppPoolName
		$appPool | Set-ItemProperty -Name "managedRuntimeVersion" -Value $iisAppPoolDotNetVersion
	}

	write-host "App pool ready"

	#navigate to the sites root
	cd IIS:\Sites\

	#check if the site exists
	if (!(Test-Path IIS:\Sites\$iisAppName -pathType container))
	{
		#create the site
        $iisApp = New-Website -Name $iisAppName -ApplicationPool $iisAppPoolName -PhysicalPath $directoryPath
	}

	write-host "Website ready"

	#Stop the application pool if running
	if((get-WebAppPoolState -name $iisAppPoolName).Value -eq "Started")
	{
		# Stop the app pool
		Stop-WebAppPool -Name $iisAppPoolName
	}
	write-host "App pool stopped"
}
CATCH
{
	Write-Warning $_
        if ($_ -ne "") {$errvar = $_}
        exit 1    #This command instructs the session to exit and return an exit code value of 1, which causes CodeDeploy to fail the deployment.
}
FINALLY
{
}
