var ContactUs = function () {

    return {
        //main function to initiate the module
        init: function () {
			var map;
			$(document).ready(function(){
			  map = new GMaps({
				div: '#map',
				  lat: 34.0084669461605, 
				  lng: -6.827460626792877
			  });
			   var marker = map.addMarker({
				   lat: 34.0084669461605,
				   lng: -6.827460626792877,
				   title: 'Minist&egrave;re de l’Industrie, du Commerce et de l’Economie Verte et Numérique, Rabat',
		            infoWindow: {
						content: "<b>Loop, Inc.</b> 1 Avenue Tadla, Quartier Mabell<br>Rabat, CP 10180"  /*"<b>Loop, Inc.</b> 795 Park Ave, Suite 120<br>San Francisco, CA 94107"*/ 
		            }
		        });

			   marker.infoWindow.open(map, marker);
			});
        }
    };
}();
