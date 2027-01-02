-- Luminarch: milestone rewards. Takes its owner to the Town Network, as often as they like. Property 45004 says where. See Luminarch/ACHIEVEMENTS.md
DELETE FROM `weenie` WHERE `class_Id` = 4500127;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500127, 'lum4500127-townnetworkgem', 38, '2027-01-01 00:00:00') /* Gem */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500127, 1, 2048)
     , (4500127, 3, 83)
     , (4500127, 5, 10)
     , (4500127, 8, 10)
     , (4500127, 16, 8)
     , (4500127, 18, 1)
     , (4500127, 19, 0)
     , (4500127, 33, 1)
     , (4500127, 93, 1044)
     , (4500127, 94, 16)
     , (4500127, 114, 1)
     , (4500127, 280, 450);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500127, 22, True)
     , (4500127, 63, True)
     , (4500127, 69, False);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500127, 76, 0.5)
     , (4500127, 167, 30);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500127, 1, 'Town Network Sending Gem')
     , (4500127, 14, 'Double click on this gem to go to the Town Network. It is never used up.')
     , (4500127, 16, 'A gem for those who have come far. It hums softly, as if it knew the way.')
     , (4500127, 45004, 'townnetwork');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500127, 1, 33556769)
     , (4500127, 3, 536870932)
     , (4500127, 6, 67111919)
     , (4500127, 8, 100688555)
     , (4500127, 22, 872415275);
