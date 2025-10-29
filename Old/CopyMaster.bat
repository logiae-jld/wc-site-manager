echo off 

rem Setup Folders
md "d:\master\FTP Site Manager 3"
md "d:\master\FTP Site Manager 3\en"
md "d:\master\FTP Site Manager 3\fr"

rem Copy Application and DLLs
copy Release\*.DLL "d:\master\FTP Site Manager 3" /Y 
copy Release\*.EXE "d:\master\FTP Site Manager 3" /Y 

rem Copy resources
xcopy obj\x86\Release\en\*.* "d:\master\FTP Site Manager 3\en\*.*" /Y 
xcopy obj\x86\Release\fr\*.* "d:\master\FTP Site Manager 3\fr\*.*" /Y 

rem Copy Dependencies
copy "D:\Prog\FTP Site Manager\obj\Release\LMFTPUtil.dll" "d:\master\FTP Site Manager 3"
copy "D:\Prog\FTP Site Manager\obj\Release\LMFTPUtilWRP.dll" "d:\master\FTP Site Manager 3"

rem Cleanup crap
del "D:\Master\FTP Site Manager 3\FTPSiteManager3.vshost.exe"