-- Luminarch: a letter of Maelis Thorne. See Luminarch/WEEKLY-DUNGEONS.md. Made by creature-tools/weekly.py
DELETE FROM `weenie` WHERE `class_Id` = 4500485;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500485, 'lum4500485-letter4500485', 8, '2027-01-02 00:00:00') /* Book */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500485, 1, 8192)
     , (4500485, 5, 5)
     , (4500485, 8, 5)
     , (4500485, 9, 0)
     , (4500485, 16, 8)
     , (4500485, 19, 0)
     , (4500485, 33, 0)
     , (4500485, 93, 1044);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500485, 22, True)
     , (4500485, 69, True);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500485, 1, 'Maelis''s Letter')
     , (4500485, 16, 'The ink is still wet in places.');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500485, 1, 33554773)
     , (4500485, 3, 536870932)
     , (4500485, 8, 100667503)
     , (4500485, 22, 872415275);

INSERT INTO `weenie_properties_book` (`object_Id`, `max_Num_Pages`, `max_Num_Chars_Per_Page`)
VALUES (4500485, 5, 1000);

INSERT INTO `weenie_properties_book_page_data` (`object_Id`, `page_Id`, `author_Id`, `author_Name`, `author_Account`, `ignore_Author`, `page_Text`)
VALUES (4500485, 0, 4294967295, 'Maelis Thorne', 'prewritten', True, 'Traveler,

The chalk is fresh. Two people told me so, and one brought me the dust on a sleeve.

So I took down my grandfather''s book, the one with all his maps, and laid the places that woke up in a row. They are in order. One page after the other, as if somebody were reading it from the front.')
     , (4500485, 1, 4294967295, 'Maelis Thorne', 'prewritten', True, 'THASALI
29.4S 24.5E

His orders were to hold the gate until he was relieved. That was some four hundred years ago. Last week he began to shout at his men for falling asleep, and they got up.

Relieve him, if you would. He has earned it.')
     , (4500485, 2, 4294967295, 'Maelis Thorne', 'prewritten', True, 'MARTINATE HOLDING
59.5N 77.1W

It asks everyone the same three questions. Nobody will tell me what they are. One of my people answered the first and has been rather quiet since.

Send someone who doesn''t like to talk.')
     , (4500485, 3, 4294967295, 'Maelis Thorne', 'prewritten', True, 'SAND SHALLOW
11.5S 0.7E

The sand in there is moving uphill. At the top of it sits a queen whose name was cut out of every wall, so that nobody would ever say it again. Someone has said it.

Only the strongest.')
     , (4500485, 4, 4294967295, 'Maelis Thorne', 'prewritten', True, 'One of them is enough. Thin out the crowd, and the one who leads it will come.

I have put the book on the high shelf. I know that this is silly.

- Maelis');
