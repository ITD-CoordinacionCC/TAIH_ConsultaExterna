-- Un espacio queda ocupado cuando se agenda una cita en él y se libera si la cita se cancela.
ALTER TABLE espacios ADD COLUMN ocupado boolean NOT NULL DEFAULT false;
