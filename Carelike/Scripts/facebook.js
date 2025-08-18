function InitialiseFacebook(appId) {
    var name = "";
    var email = "";
    window.fbAsyncInit = function () {
        FB.init({
            appId: appId,
            status: true,
            cookie: true,
            xfbml: true
        });

        FB.Event.subscribe('auth.login', function (response) {
            //debugger;
            getCurrentUserInfo(response);
            var credentials = { uid: response.authResponse.userID, accessToken: response.authResponse.accessToken, name: name, emailId: email };
            SubmitLogin(credentials);
        });

        FB.getLoginStatus(function (response) {
            //debugger;
            if (response.status === 'connected') {
                getCurrentUserInfo(response);
            }
            else if (response.status === 'not_authorized') { alert("user is not authorised"); }
            else { getCurrentUserInfo(response); }
        });

        function getCurrentUserInfo() {
            try {
                FB.api('/me', function (userInfo) {
                    name = userInfo.name;
                    if (userInfo.email != undefined)
                        email = userInfo.email;
                });
            }
            catch (err) {
                name = "";
                email = "";
            }
        }

        function SubmitLogin(credentials) {
            $.ajax({
                url: "/SocialLogin/FacebookLogin",
                type: "POST",
                data: credentials,
                error: function () {
                    alert("error logging in to your facebook account.");
                },
                success: function () {
                    window.location.reload();
                }
            });
        }

    };

    (function (d) {
        var js, id = 'facebook-jssdk', ref = d.getElementsByTagName('script')[0];
        if (d.getElementById(id)) {
            return;
        }
        js = d.createElement('script');
        js.id = id;
        js.async = true;
        js.src = "//connect.facebook.net/en_US/all.js";
        ref.parentNode.insertBefore(js, ref);
    }(document));

}