const http = require('http');
const fs = require('fs');
const path = require('path');

const video = path.join(__dirname, 'video.mp4');

http.createServer((req, res) => {
    if (req.url === '/') {
        res.writeHead(200, { 'Content-Type': 'text/html; charset=utf-8' });
        res.end(fs.readFileSync(path.join(__dirname, 'index.html')));
    } else if (req.url === '/video') {
        const range = req.headers.range;
        if (!range) {
            res.writeHead(400, { 'Content-Type': 'text/plain; charset=utf-8' });
            res.end('Manca l\'header Range');
            return;
        }

        const dimensione = fs.statSync(video).size;
        const inizio = Number(range.replace('bytes=', '').split('-')[0]);
        if (isNaN(inizio) || inizio >= dimensione) {
            res.writeHead(416);
            res.end();
            return;
        }
        const fine = Math.min(inizio + 1000000, dimensione) - 1;

        res.writeHead(206, {
            'Content-Range': 'bytes ' + inizio + '-' + fine + '/' + dimensione,
            'Accept-Ranges': 'bytes',
            'Content-Length': fine - inizio + 1,
            'Content-Type': 'video/mp4'
        });
        fs.createReadStream(video, { start: inizio, end: fine }).pipe(res);
    } else {
        res.writeHead(404);
        res.end('Pagina non trovata');
    }
}).listen(3000, () => console.log('Server avviato su http://localhost:3000'));
