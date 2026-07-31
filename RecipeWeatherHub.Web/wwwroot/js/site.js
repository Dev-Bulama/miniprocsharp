(() => {
  const spinner = '<div class="text-center py-4"><div class="spinner-border text-success" role="status"></div></div>';
  const error = message => `<div class="alert alert-warning">${message}</div>`;
  const request = (url, target) => { $(target).html(spinner); return $.get(url).done(html => $(target).html(html)).fail(xhr => $(target).html(error(xhr.responseJSON?.message || 'Something went wrong. Please try again.'))); };
  $(document).on('submit', '#recipeForm', function (event) { event.preventDefault(); const query = $('#recipeQuery').val().trim(); if (query.length < 2) return $('#recipeResults').html(error('Enter at least two characters.')); request(`/Recipe/Search?query=${encodeURIComponent(query)}`, '#recipeResults'); });
  $(document).on('submit', '#weatherForm', function (event) { event.preventDefault(); const city = $('#cityQuery').val().trim(); if (city.length < 2) return $('#weatherResult').html(error('Enter at least two characters.')); request(`/Weather/Search?city=${encodeURIComponent(city)}&units=${$('#unitSelect').val()}`, '#weatherResult'); });
  $('#themeToggle').on('click', () => { document.body.classList.toggle('dark-mode'); localStorage.setItem('rwh-theme', document.body.classList.contains('dark-mode') ? 'dark' : 'light'); });
  if (localStorage.getItem('rwh-theme') === 'dark') document.body.classList.add('dark-mode');
  if ($('#appToast .toast-body').text().trim()) bootstrap.Toast.getOrCreateInstance(document.getElementById('appToast')).show();
})();
