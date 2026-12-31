-- Luminarch: leads to our version of this dungeon, landblock 5B46 in variation 2. Property 45001 is the variation, 45002 the enlightenments and 45003 the Creature augmentations a player needs
DELETE FROM `weenie` WHERE `class_Id` = 4500225;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500225, 'lum4500225-searingtuskercave', 7, '2026-12-30 00:00:00') /* Portal */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500225, 1, 65536)
     , (4500225, 16, 32)
     , (4500225, 93, 3084)
     , (4500225, 111, 49)
     , (4500225, 133, 4)
     , (4500225, 45001, 2)
     , (4500225, 45002, 43)
     , (4500225, 45003, 250);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500225, 1, True)
     , (4500225, 11, False)
     , (4500225, 12, True)
     , (4500225, 13, True)
     , (4500225, 15, True);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500225, 54, -0.1);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500225, 1, 'Searing Tusker Cave');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500225, 1, 33555923)
     , (4500225, 2, 150994947)
     , (4500225, 8, 100667499);

INSERT INTO `weenie_properties_position` (`object_Id`, `position_Type`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (4500225, 2, 0x5B460100, 70.0456, -94.1599, -41.995, 1, 0, 0, 0);
