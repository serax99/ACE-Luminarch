-- Luminarch: a letter of Maelis Thorne. See Luminarch/WEEKLY-DUNGEONS.md. Made by creature-tools/weekly.py
DELETE FROM `weenie` WHERE `class_Id` = 4500484;

INSERT INTO `weenie` (`class_Id`, `class_Name`, `type`, `last_Modified`)
VALUES (4500484, 'lum4500484-letter4500484', 8, '2027-01-02 00:00:00') /* Book */;

INSERT INTO `weenie_properties_int` (`object_Id`, `type`, `value`)
VALUES (4500484, 1, 8192)
     , (4500484, 5, 5)
     , (4500484, 8, 5)
     , (4500484, 9, 0)
     , (4500484, 16, 8)
     , (4500484, 19, 0)
     , (4500484, 33, 0)
     , (4500484, 93, 1044);

INSERT INTO `weenie_properties_bool` (`object_Id`, `type`, `value`)
VALUES (4500484, 22, True)
     , (4500484, 69, True);

INSERT INTO `weenie_properties_string` (`object_Id`, `type`, `value`)
VALUES (4500484, 1, 'Maelis''s Letter')
     , (4500484, 16, 'The ink is still wet in places.');

INSERT INTO `weenie_properties_d_i_d` (`object_Id`, `type`, `value`)
VALUES (4500484, 1, 33554773)
     , (4500484, 3, 536870932)
     , (4500484, 8, 100667503)
     , (4500484, 22, 872415275);

INSERT INTO `weenie_properties_book` (`object_Id`, `max_Num_Pages`, `max_Num_Chars_Per_Page`)
VALUES (4500484, 5, 1000);

INSERT INTO `weenie_properties_book_page_data` (`object_Id`, `page_Id`, `author_Id`, `author_Name`, `author_Account`, `ignore_Author`, `page_Text`)
VALUES (4500484, 0, 4294967295, 'Maelis Thorne', 'prewritten', True, 'Traveler,

Three more. And a curious thing: whoever comes back tells me of a small cross in chalk, low on the wall, just where the daylight gives out.

I laughed when I first heard it. My grandfather Aldous marked his way like that. But so does everyone who goes underground and hopes to come up again.')
     , (4500484, 1, 4294967295, 'Maelis Thorne', 'prewritten', True, 'SWAMP RUIN
25.0S 52.2E

The mosswarts have swept the floors. Mosswarts! They have set out forty small stools in front of one large one, and every evening they sit down and listen. I would dearly like to know what she tells them.

A good first errand.')
     , (4500484, 2, 4294967295, 'Maelis Thorne', 'prewritten', True, 'THE PANOPTICON
59.1S 84.0W

It was built so that one guard could see every cell. The guard left long ago. My man came back quite sure that he had been watched, politely and without a pause, from the moment he lit his torch.

Someone calm, please.')
     , (4500484, 3, 4294967295, 'Maelis Thorne', 'prewritten', True, 'SLITHIS PIT
70.2S 94.4E

The water has gone down, and something stayed behind when it did. The arms in the pit no longer grab at whatever passes. They wait for him to point.

Bring rope, and your strongest friends.')
     , (4500484, 4, 4294967295, 'Maelis Thorne', 'prewritten', True, 'You need visit only one. Thin out what has gathered, and wait for the one they gather around.

If you see the chalk, run a finger over it, and tell me whether it is old.

- Maelis');
