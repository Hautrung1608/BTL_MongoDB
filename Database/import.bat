@echo off
REM Import 4 collection vao database BookStoreDb (xoa du lieu cu cua collection truoc khi import).
REM Yeu cau: MongoDB dang chay o localhost:27017 va co mongoimport (MongoDB Database Tools) trong PATH,
REM hoac sua bien MONGOIMPORT ben duoi thanh duong dan day du.
set MONGOIMPORT=mongoimport
set URI=mongodb://localhost:27017
cd /d "%~dp0"
for %%c in (Category Publisher Book User) do (
    %MONGOIMPORT% --uri %URI% --db BookStoreDb --collection %%c --jsonArray --drop --file %%c.json
)
pause
