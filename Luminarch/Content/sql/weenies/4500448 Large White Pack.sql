-- Luminarch: coin shop. A pack for 102 items. See Luminarch/COIN-SHOP.md
DELETE FROM `weenie` WHERE `class_Id` = 4500448;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500448, 'lum4500448-largewhitepack', 21, '2027-01-01 00:00:00') /* Container */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500448, 1, 512)
     , (4500448, 3, 61)
     , (4500448, 5, 15)
     , (4500448, 6, 102)
     , (4500448, 7, 0)
     , (4500448, 8, 200)
     , (4500448, 9, 0)
     , (4500448, 16, 56)
     , (4500448, 19, 65)
     , (4500448, 93, 1044)
     , (4500448, 96, 2000);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500448, 22, True);

INSERT INTO `weenie_properties_float` (`object_Id`, `type`, `value`)
VALUES (4500448, 39, 1.75)
     , (4500448, 54, 0.5);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500448, 1, 'Large White Pack')
     , (4500448, 16, 'A roomy pack that holds 102 items.');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500448, 1, 33554769)
     , (4500448, 3, 536870932)
     , (4500448, 6, 67111919)
     , (4500448, 7, 268435867)
     , (4500448, 8, 100670391)
     , (4500448, 22, 872415275);
