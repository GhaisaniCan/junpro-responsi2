DROP FUNCTION IF EXISTS fn_list_developer();
DROP FUNCTION IF EXISTS fn_list_proyek();
DROP FUNCTION IF EXISTS fn_insert_developer(VARCHAR, INT, VARCHAR, INT, INT);
DROP FUNCTION IF EXISTS fn_update_developer(INT, VARCHAR, INT, VARCHAR, INT, INT);
DROP FUNCTION IF EXISTS fn_delete_developer(INT);
DROP FUNCTION IF EXISTS fn_delete_developer(INT, VARCHAR, INT, VARCHAR, INT, INT);

DROP TABLE IF EXISTS tb_developer;
DROP TABLE IF EXISTS tb_proyek;
DROP SEQUENCE IF EXISTS developer_id;

CREATE SEQUENCE developer_id START WITH 1;

CREATE TABLE tb_proyek (
	id INT PRIMARY KEY,
	nama_proyek VARCHAR(50) NOT NULL UNIQUE,
	client VARCHAR(50) NOT NULL,
	budget INT NOT NULL DEFAULT 0 CHECK (budget >= 0)
);

CREATE TABLE tb_developer (
	id INT PRIMARY KEY DEFAULT nextval('developer_id'),
	id_proyek INT NOT NULL,
	nama_dev VARCHAR(50) NOT NULL,
	status_kontrak VARCHAR(50) NOT NULL CHECK (status_kontrak IN ('freelance', 'full time')),
	fitur_selesai INT NOT NULL CHECK (fitur_selesai >= 0),
	jumlah_bug INT NOT NULL CHECK (jumlah_bug >= 0),
	CONSTRAINT fk_tb_proyek FOREIGN KEY (id_proyek)
		REFERENCES tb_proyek (id) ON DELETE RESTRICT
);

CREATE OR REPLACE FUNCTION fn_list_proyek()
RETURNS TABLE (id INT, nama_proyek VARCHAR, client VARCHAR, budget INT)
LANGUAGE sql
AS $$
	SELECT p.id, p.nama_proyek, p.client, p.budget
	FROM tb_proyek AS p
	ORDER BY p.id;
$$;

CREATE OR REPLACE FUNCTION fn_list_developer()
RETURNS TABLE (
	id INT,
	nama VARCHAR,
	status_kontrak VARCHAR,
	fitur_selesai INT,
	jumlah_bug INT,
	nama_proyek VARCHAR,
	client VARCHAR,
	budget INT
)
LANGUAGE sql
AS $$
	SELECT d.id, d.nama_dev, d.status_kontrak, d.fitur_selesai,
		   d.jumlah_bug, p.nama_proyek, p.client, p.budget
	FROM tb_developer AS d
	INNER JOIN tb_proyek AS p ON p.id = d.id_proyek
	ORDER BY d.id;
$$;

CREATE OR REPLACE FUNCTION fn_insert_developer(
	_nama_dev VARCHAR,
	_id_proyek INT,
	_status_kontrak VARCHAR,
	_fitur_selesai INT,
	_jumlah_bug INT
)
RETURNS INT
LANGUAGE plpgsql
AS $$
BEGIN
	INSERT INTO tb_developer (nama_dev, id_proyek, status_kontrak, fitur_selesai, jumlah_bug)
	VALUES (_nama_dev, _id_proyek, _status_kontrak, _fitur_selesai, _jumlah_bug);
	RETURN 1;
END;
$$;

CREATE OR REPLACE FUNCTION fn_update_developer(
	_id INT,
	_nama_dev VARCHAR,
	_id_proyek INT,
	_status_kontrak VARCHAR,
	_fitur_selesai INT,
	_jumlah_bug INT
)
RETURNS INT
LANGUAGE plpgsql
AS $$
BEGIN
	UPDATE tb_developer
	SET nama_dev = _nama_dev,
		id_proyek = _id_proyek,
		status_kontrak = _status_kontrak,
		fitur_selesai = _fitur_selesai,
		jumlah_bug = _jumlah_bug
	WHERE id = _id;

	IF NOT FOUND THEN
		RETURN 0;
	END IF;

	RETURN 1;
END;
$$;

CREATE OR REPLACE FUNCTION fn_delete_developer(_id INT)
RETURNS INT
LANGUAGE plpgsql
AS $$
BEGIN
	DELETE FROM tb_developer
	WHERE id = _id;

	IF NOT FOUND THEN
		RETURN 0;
	END IF;

	RETURN 1;
END;
$$;

INSERT INTO tb_proyek (id, nama_proyek, client, budget) VALUES
	(1, 'P1', 'Rigel', 100),
	(2, 'P2', 'izzy', 120),
	(3, 'P3', 'Hama', 67),
	(4, 'P4', 'Raul', 120),
	(5, 'P5', 'Waltuh', 120);

INSERT INTO tb_developer (id, id_proyek, nama_dev, status_kontrak, fitur_selesai, jumlah_bug)
VALUES (1, 1, 'Yanto', 'full time', 5, 5);

SELECT setval('developer_id', (SELECT MAX(id) FROM tb_developer));
