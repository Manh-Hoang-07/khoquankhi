const fs = require('fs');
const path = require('path');
const secrets = require('./secrets');

const file = path.join(secrets.baseDir, 'alert-video.log');
const maxSize = 5 * 1024 * 1024;

function write(level, event, details) {
    const entry = JSON.stringify({
        time: new Date().toISOString(),
        level: level,
        event: event,
        details: details || {}
    });
    try {
        if (fs.existsSync(file) && fs.statSync(file).size > maxSize) {
            if (fs.existsSync(file + '.old')) fs.unlinkSync(file + '.old');
            fs.renameSync(file, file + '.old');
        }
        fs.appendFileSync(file, entry + '\r\n');
    } catch (err) {
        console.error('[alert-video] cannot write ' + file + ': ' + err.message);
    }
    console.log('[alert-video] ' + entry);
}

module.exports = {
    info: function (event, details) { write('info', event, details); },
    warn: function (event, details) { write('warn', event, details); },
    error: function (event, details) { write('error', event, details); }
};
