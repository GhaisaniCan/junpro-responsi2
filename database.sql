DROP TABLE IF EXISTS tb_developer;
DROP TABLE IF EXISTS tb_proyek;
DROP SEQUENCE IF EXISTS developer_id;

CREATE SEQUENCE IF NOT EXISTS developer_id START 1;

CREATE TABLE IF NOT EXISTS tb_proyek (
	id INT PRIMARY KEY,
	nama_proyek VARCHAR(50) NOT NULL UNIQUE,
	client VARCHAR(50) NOT NULL,
	budget INT NOT NULL DEFAULT 0 CHECK (budget >= 0)
);

CREATE TABLE IF NOT EXISTS tb_developer (
	id INT PRIMARY KEY DEFAULT nextval('developer_id'),
	id_proyek INT NOT NULL,
	nama_dev VARCHAR(50) NOT NULL,
	status_kontrak VARCHAR(50) NOT NULL CHECK (status_kontrak in ('freelance', 'full time')),
	fitur_selesai INT NOT NULL,
	jumlah_bug INT NOT NULL,
	CONSTRAINT fk_tb_proyek FOREIGN KEY (id_proyek) 
		REFERENCES tb_proyek (id) ON DELETE RESTRICT
);



-- READ proyek
CREATE OR REPLACE FUNCTION fn_list_proyek()
RETURNS TABLE (id INT, nama_proyek VARCHAR, client VARCHAR, budget INT) 
LANGUAGE plpgsql AS $$
BEGIN
	RETURN QUERY
	SELECT p.id, p.nama_proyek, p.client, p.budget
	FROM tb_proyek p;
END;
$$;

--select * from fn_list_proyek();

-- READ Developer
CREATE OR REPLACE FUNCTION fn_list_developer()
RETURNS TABLE (id INT, nama VARCHAR, status_kontrak VARCHAR, fitur_selessai INT, jumlah_bug INT, nama_proyek VARCHAR,
	client VARCHAR, budget INT) 
LANGUAGE plpgsql AS $$
BEGIN
	RETURN QUERY
	SELECT d.id, d.nama_dev, d.status_kontrak,  d.fitur_selesai, d.jumlah_bug, p.nama_proyek, p.client, p.budget
	FROM tb_developer d
	INNER JOIN tb_proyek p ON d.id_proyek = p.id
	ORDER BY d.id;
END;
$$;


INSERT INTO tb_proyek (id, nama_proyek, client, budget) VALUES 
	(1,'Web Company Profile', 'CV sejahtera', 8000000),
	(2,'Sistem Parkir QR', 'Dinas Perhubungan', 15000000),
	(3,'IoT Agriculture App', 'Tani Maju Indonesia', 25000000),
	(4,'E-commerce Startup', 'PT Maju Mundur', 100000000),
	(5,'AI Fraud Detection', 'Unicorn Fintech', 150000000);

INSERT INTO tb_developer (id, id_proyek, nama_dev, status_kontrak, fitur_selesai, jumlah_bug) Values 
	(1, 1, 'Yanto', 'full time', 5, 420),
	(2, 2, 'Yanto', 'full time', 6, 69),
	(3, 3, 'Yanto', 'full time', 67, 67),
	(4, 4, 'Yanto', 'full time', 87, 67),
	(5, 5, 'Yanto', 'full time', 99, 66);

select * from fn_list_developer();


-- CREATE developer
CREATE OR REPLACE FUNCTION fn_insert_developer (_nama_dev VARCHAR, 
												_id_proyek INT, _status_kontrak VARCHAR, _fiur_selesai INT, _jumlah_bug INT)
RETURNS INT
LANGUAGE plpgsql AS $$
BEGIN
	INSERT INTO tb_developer (nama_dev, id_proyek, status_kontrak, fitur_selesai, jumlah_bug) VALUES (
	_nama_dev, _id_proyek, _status_kontrak, _fitur_selesai, _jumlah_bug);
	return 1;
	EXCEPTION WHEN OTHERS THEN
	return 0;
END;
$$;



CREATE OR REPLACE FUNCTION fn_update_developer (_id INT, _nama_dev VARCHAR, 
												_id_proyek INT, _status_kontrak VARCHAR, _fiur_selesai INT, _jumlah_bug INT)
RETURNS INT
LANGUAGE plpgsql AS $$
BEGIN
	UPDATE tb_developer
		SET 
		nama_dev=_nama_dev, 
		id_proyek=_id_proyek, 
		status_kontrak=_status_kontrak, 
		fitur_selesai=_fitur_selesai, 
		jumlah_bug=_jumlah_bug
		WHERE id = _id;
	return 1;
	EXCEPTION WHEN OTHERS THEN
	return 0;
END;
$$;


-- Delete developer
CREATE OR REPLACE FUNCTION fn_delete_developer (_id INT, _nama_dev VARCHAR, 
												_id_proyek INT, _status_kontrak VARCHAR, _fiur_selesai INT, _jumlah_bug INT)
RETURNS INT
LANGUAGE plpgsql AS $$
BEGIN
	DELETE from tb_developer
		WHERE id = _id;
	return 1;
	EXCEPTION WHEN OTHERS THEN
	return 0;
END;
$$;



