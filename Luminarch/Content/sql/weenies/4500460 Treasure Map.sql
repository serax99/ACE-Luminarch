-- Luminarch: treasure maps. Monsters drop it. The server fills in where it leads. See Luminarch/TREASURE-MAPS.md
DELETE FROM `weenie` WHERE `class_Id` = 4500460;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500460, 'lum4500460-treasuremap', 38, '2027-01-02 00:00:00') /* Gem */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500460, 1, 128)
     , (4500460, 5, 25)
     , (4500460, 8, 10)
     , (4500460, 16, 8)
     , (4500460, 18, 1)
     , (4500460, 19, 0)
     , (4500460, 33, 0)
     , (4500460, 93, 1044)
     , (4500460, 94, 16);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500460, 22, True)
     , (4500460, 69, True);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500460, 1, 'Treasure Map')
     , (4500460, 14, 'Use this map to find the way to the treasure. Use it again at the spot to dig.')
     , (4500460, 16, 'The map is blank.');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500460, 1, 33558748)
     , (4500460, 3, 536870932)
     , (4500460, 8, 100676545)
     , (4500460, 22, 872415275);
