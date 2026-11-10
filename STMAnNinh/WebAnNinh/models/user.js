var express     = require("express"),
    app         = express(),
    bodyParser  = require("body-parser"),
    sql         = require("mssql"),
    crypto      = require("crypto")

var users = [];

var LoadUsers = function (configFile)
{
	try{
  		const pool = new sql.ConnectionPool(configFile.configDBCAM, err => {
  		    if (err) {
  		        console.log(err);
  		    } else {
  		        console.log("sql User ok");
  		        pool.request() // or: new sql.Request(pool1)
  			    .query('select * from tblUser where [Right] < 10', (err, result) => {
  			        if (err) {
  		                console.log(err);
  		            } else {
  		                for (var i = 0; i < result.recordset.length; i++) {
                        // console.log(result.recordset[i]);
                        // console.log(result.recordset[i]);
  			                users.push({
  			                    ID: result.recordset[i].ID,
  			                    // UserName: result.recordset[i].UserName,
                            UserName: result.recordset[i].Name,
                            LoginWeb: result.recordset[i].Login,
                            PasswordWeb: result.recordset[i].Password
  			                    // LoginWeb: Decrypt(result.recordset[i].LoginWeb),
  			                    // PasswordWeb: Decrypt(result.recordset[i].PasswordWeb)
  			                });
  			            }
  			            //console.log("User: " + users.length);
  		            }

  		        });
  		    }
  		})
  		sql.close();
	}
	catch (err) {
		console.log(err);
	}
}

var CheckUser = function (login, password)
{
	for (var i = 0; i < users.length; i++) {
		if (users[i].LoginWeb == login && users[i].PasswordWeb == password)
			return true;
	}
	return false;
}
var GetUser = function (login, password)
{
	for (var i = 0; i < users.length; i++) {
		if (users[i].LoginWeb == login && users[i].PasswordWeb == password)
		{
			return users[i];
		}
	}
	return null;
}
let GetUserByID = function (id) {
	for (var i = 0; i < users.length; i++) {
		if (users[i].ID === id)
			return users[i];
	}
	return null;
};

function Encrypt(toEncrypt)
{
	var key = 'toiyeubienbac0000000000000000000'; //replace with your key
	var iv = 'toiyeubienbac000'; //replace with your IV
	var cipher = crypto.createCipheriv('aes256', key, iv)
	var crypted = cipher.update(toEncrypt, 'utf8', 'base64')
	crypted += cipher.final('base64');

	return crypted;
}

function Decrypt(toDecrypt)
{
	var key = 'toiyeubienbac0000000000000000000'; //replace with your key
	var iv = 'toiyeubienbac000'; //replace with your IV
	var decipher = crypto.createDecipheriv('aes256', key, iv);
	var encrypted = new Buffer.from(toDecrypt, 'base64');
	var decoded = decipher.update(encrypted, 'binary', 'utf8');
	decoded += decipher.final('utf8');

	return decoded;
}

module.exports = {
  LoadUsers,
  CheckUser,
  GetUser,
  GetUserByID
};
