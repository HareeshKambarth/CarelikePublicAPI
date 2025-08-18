#Credit to https://forums.aws.amazon.com/message.jspa?messageID=593820

Import-Module WebAdministration

# Define global variables. $errvar will be used to store error messages upon command failures. This variable will be used to output the error message to a log file.
$errvar
$iisAppPoolName = "CarelikePublicApiPool"
$iisAppName = "CarelikePublicApi"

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

	# Start the app pool
	Start-WebAppPool -Name $iisAppPoolName

	# Start the website
	Start-Website -Name $iisAppName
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
