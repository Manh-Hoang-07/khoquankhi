module.exports = {
  isLoggedIn: function(req, res, next){
      if(req.isAuthenticated()){
          return next();
      }
      req.flash("error", "Bạn cần đăng nhập vào hệ thống.");
      res.redirect('/login');
  },
  isLoggedInBegin(req, res, next){
      if(req.isAuthenticated()){
         return next();
      }
      //req.flash("error", "Bạn cần đăng nhập vào hệ thống.");
      res.redirect("/login");
  }
}
