const express = require('express');
const app = express();
const mysql = require('mysql2');

const PORT = 3000;
const host = 'localhost'; 

// Beállítjuk a JSON-ben érkező adatok kezelését
app.use(express.json());
app.use(express.urlencoded({ extended: true }));

//kapcsolat beállítása az adatbázissal 
const conn = mysql.createConnection({
    host: 'localhost',
    user: 'root',
    password: '',
    database: 'mini_webshop',
    timezone: 'Z'
})

// Alap route
app.get('/', (req, res) => {
  res.send('Node.js szerver működik!');
});

// összes termék lekérdezése
app.get('/products', (req, res) => {
    conn.query('SELECT * FROM products', (err, result) => {
        if (err) {
            console.log(err);
            return res.status(500).json({ error: 'Hiba a lekérdezés során!' });
        }

        if (result.length === 0) {
            return res.status(404).json({ error: 'Nem található!' });
        }

        return res.status(200).json(result);
    });
});
app.post('/termekFelvitel', (req, res) => {
    const { name, price, category,inStock } = req.body;
    conn.query('INSERT INTO products (name, price, category,inStock) VALUES (?, ?, ?, ?)', [name, price, category,inStock], (err, result) => {
        if (err) {
            console.log(err);
            return res.status(500).json({ error: 'Hiba a lekérdezés során!' });
        }

        return res.status(201).json({ message: 'Termék sikeresen létrehozva!', product: result });
    });
});
app.put('/termekModositas', (req, res) => {
    const { id, name, price, category,inStock } = req.body;
    conn.query('UPDATE products SET name = ?, price = ?, category = ?, inStock = ? WHERE id = ?', [name, price, category,inStock, id], (err, result) => {
        if (err) {
            console.log(err);
            return res.status(500).json({ error: 'Hiba a lekérdezés során!' });
        }

        return res.status(200).json({ message: 'Termék sikeresen frissítve!', product: result });
    });
});
app.delete('/termekTorles', (req, res) => {
    const { id } = req.body;
    conn.query('DELETE FROM products WHERE id = ?', [id], (err, result) => {
        if (err) {
            console.log(err);
            return res.status(500).json({ error: 'Hiba a lekérdezés során!' });
        }

        return res.status(200).json({ message: 'Termék sikeresen törölve!', product: result });
    });
});
app.post('/termekSzures', (req, res) => {
    const {category, inStock } = req.body;
    conn.query('SELECT * FROM products WHERE category = ? AND inStock = ?', [category, inStock], (err, result) => {
        if (err) {
            console.log(err);
            return res.status(500).json({ error: 'Hiba a lekérdezés során!' });
        }

        return res.status(200).json(result);
    });

});


// Szerver indítása
app.listen(PORT, () => {
    console.log(`Szerver fut: http://${host}:${PORT}`);
  });