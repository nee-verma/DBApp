Add-Migration Init_Migration -o Schema/Dbo/Migrations -c AppDbContext -Verbose  
Add-Migration NET8 -o Schema/Dbo/Migrations -c AppDbContext -Verbose  

Remove-Migration -context AppDbContext -Verbose 

Update-Database -context AppDbContext -Verbose




