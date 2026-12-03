-- (Re)creates the GetAreasByPlanet stored procedure used by the Planet Scanner page.
--
-- This version matches the current schema: Area has no planetID column. Areas are linked
-- to planets through the PlanetArea junction table (many-to-many).
-- It replaces any existing GetAreasByPlanet procedure. It does not touch any tables or data.
--
-- Run with (bash):        mysql -h 127.0.0.1 -u root wikitroid < Database/GetAreasByPlanet.sql
-- Run with (PowerShell):  Get-Content Database\GetAreasByPlanet.sql | & "C:\xampp\mysql\bin\mysql.exe" -h 127.0.0.1 -u root wikitroid

DROP PROCEDURE IF EXISTS GetAreasByPlanet;

DELIMITER //

CREATE PROCEDURE GetAreasByPlanet(IN planetName VARCHAR(100))
BEGIN
    SELECT a.areaID, a.name
    FROM Area AS a
    INNER JOIN PlanetArea AS pa ON pa.areaID = a.areaID
    INNER JOIN Planet AS p ON p.planetID = pa.planetID
    WHERE p.name = planetName
    ORDER BY a.areaID;
END //

DELIMITER ;
