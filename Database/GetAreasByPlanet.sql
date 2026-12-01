-- (Re)creates the GetAreasByPlanet stored procedure used by the Planet Scanner page.
--
-- This version matches the current schema, where each Area row has a planetID foreign key.
-- It replaces any existing GetAreasByPlanet procedure (for example one that joins a PlanetArea
-- table that does not exist). It does not touch any tables or data.
--
-- Run with (bash):        mysql -h 127.0.0.1 -u root wikitroid < Database/GetAreasByPlanet.sql
-- Run with (PowerShell):  Get-Content Database/GetAreasByPlanet.sql | mysql -h 127.0.0.1 -u root wikitroid

DROP PROCEDURE IF EXISTS GetAreasByPlanet;

DELIMITER //

CREATE PROCEDURE GetAreasByPlanet(IN planetName VARCHAR(50))
BEGIN
    SELECT a.areaID, a.name
    FROM Area AS a
    INNER JOIN Planet AS p ON p.planetID = a.planetID
    WHERE p.name = planetName
    ORDER BY a.name;
END //

DELIMITER ;
