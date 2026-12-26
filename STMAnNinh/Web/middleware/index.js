module.exports = {
  isLoggedIn: function(req, res, next){
      if(req.isAuthenticated()){
          return next();
      }
      req.flash("error", "Bạn cần đăng nhập vào hệ thống.");
      if(req.method === 'GET' && req.session) req.session.returnTo = req.originalUrl;   // đăng nhập xong quay lại trang đang xem
      res.redirect('/login');
  },
  // cho các lời gọi AJAX: trả 401 thay vì chuyển trang (trang tự đưa về /login, xem views/partials/footer.ejs)
  isLoggedInApi(req, res, next){
      if(req.isAuthenticated()){
         return next();
      }
      res.status(401).send("Bạn cần đăng nhập vào hệ thống.");
  },
  isLoggedInBegin(req, res, next){
      if(req.isAuthenticated()){
         return next();
      }
      //req.flash("error", "Bạn cần đăng nhập vào hệ thống.");
      res.redirect("/login");
  }
}
