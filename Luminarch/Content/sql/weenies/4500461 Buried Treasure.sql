-- Luminarch: treasure maps. What a treasure map leads to. The server fills it. See Luminarch/TREASURE-MAPS.md
DELETE FROM `weenie` WHERE `class_Id` = 4500461;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500461, 'lum4500461-buriedtreasure', 20, '2027-01-02 00:00:00') /* Chest */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500461, 1, 512)
     , (4500461, 5, 9000)
     , (4500461, 6, -1)
     , (4500461, 7, -1)
     , (4500461, 8, 3000)
     , (4500461, 16, 48)
     , (4500461, 19, 0)
     , (4500461, 93, 1048)
     , (4500461, 96, 5000)
     , (4500461, 100, 1);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500461, 1, True)
     , (4500461, 2, False)
     , (4500461, 3, False)
     , (4500461, 12, True)
     , (4500461, 13, False)
     , (4500461, 33, False)
     , (4500461, 34, False);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500461, 54, 1);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500461, 1, 'Buried Treasure')
     , (4500461, 14, 'Use this item to open it and see its contents.')
     , (4500461, 16, 'An old chest, still covered with earth.');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500461, 1, 33554556)
     , (4500461, 2, 150994948)
     , (4500461, 3, 536870945)
     , (4500461, 8, 100667424)
     , (4500461, 22, 872415275);
