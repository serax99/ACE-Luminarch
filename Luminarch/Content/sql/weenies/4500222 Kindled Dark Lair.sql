-- Luminarch: leads to our version of this dungeon, landblock 0283 in variation 2. Property 45001 is the variation, 45002 the enlightenments and 45003 the Creature augmentations a player needs
DELETE FROM `weenie` WHERE `class_Id` = 4500222;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500222, 'lum4500222-kindleddarklair', 7, '2026-12-30 00:00:00') /* Portal */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500222, 1, 65536)
     , (4500222, 16, 32)
     , (4500222, 93, 3084)
     , (4500222, 111, 49)
     , (4500222, 133, 4)
     , (4500222, 45001, 2)
     , (4500222, 45002, 5)
     , (4500222, 45003, 25);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500222, 1, True)
     , (4500222, 11, False)
     , (4500222, 12, True)
     , (4500222, 13, True)
     , (4500222, 15, True);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500222, 54, -0.1);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500222, 1, 'Kindled Dark Lair');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500222, 1, 33555922)
     , (4500222, 2, 150994947)
     , (4500222, 8, 100667499);

INSERT INTO `weenie_properties_position` (`object_Id`, `position_Type`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (4500222, 2, 0x0283015A, 10.2, -3.8, 0, 0, 0, 0, -1);
