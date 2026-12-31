-- Luminarch: leads to our version of this dungeon, landblock 6679 in variation 2. Property 45001 is the variation, 45002 the enlightenments and 45003 the Creature augmentations a player needs
DELETE FROM `weenie` WHERE `class_Id` = 4500224;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500224, 'lum4500224-blazingcrumblingempyreanmansion', 7, '2026-12-30 00:00:00') /* Portal */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500224, 1, 65536)
     , (4500224, 16, 32)
     , (4500224, 93, 3084)
     , (4500224, 111, 49)
     , (4500224, 133, 4)
     , (4500224, 45001, 2)
     , (4500224, 45002, 28)
     , (4500224, 45003, 150);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500224, 1, True)
     , (4500224, 11, False)
     , (4500224, 12, True)
     , (4500224, 13, True)
     , (4500224, 15, True);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500224, 54, -0.1);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500224, 1, 'Blazing Crumbling Empyrean Mansion');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500224, 1, 33555923)
     , (4500224, 2, 150994947)
     , (4500224, 8, 100667499);

INSERT INTO `weenie_properties_position` (`object_Id`, `position_Type`, `obj_Cell_Id`, `origin_X`, `origin_Y`, `origin_Z`, `angles_W`, `angles_X`, `angles_Y`, `angles_Z`)
VALUES (4500224, 2, 0x66790275, 13.6, -70, 0, 1, 0, 0, 0);
