-- Luminarch: leads to our version of this dungeon, landblock 5749 in variation 2. Property 45001 is the variation, 45002 the enlightenments and 45003 the Creature augmentations a player needs
DELETE FROM `weenie` WHERE `class_Id` = 4500223;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500223, 'lum4500223-gleamingtuskerlodge', 7, '2026-12-30 00:00:00') /* Portal */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500223, 1, 65536)
     , (4500223, 16, 32)
     , (4500223, 93, 3084)
     , (4500223, 111, 49)
     , (4500223, 133, 4)
     , (4500223, 45001, 2)
     , (4500223, 45002, 15)
     , (4500223, 45003, 75);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500223, 1, True)
     , (4500223, 11, False)
     , (4500223, 12, True)
     , (4500223, 13, True)
     , (4500223, 15, True);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500223, 54, -0.1);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500223, 1, 'Gleaming Tusker Lodge');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500223, 1, 33555922)
     , (4500223, 2, 150994947)
     , (4500223, 8, 100667499);

INSERT INTO `weenie_properties_position` (`object_Id`, `position_Type`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (4500223, 2, 0x57490102, 50, -150, 0.005, 1, 0, 0, 0);
