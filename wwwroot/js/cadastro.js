const form = document.getElementById('form-cadastro');
const inputNome = document.getElementById('nome');
const inputEmail = document.getElementById('email');
const inputTelefone = document.getElementById('telefone');
const inputCpf = document.getElementById('cpf');
const botao = form.querySelector('button[type="submit"]');

inputTelefone.addEventListener('input', (e) => {
  let valor = e.target.value.replace(/\D/g, '');

  if (valor.startsWith('55')) {
    valor = valor.slice(2);
  }

  valor = valor.slice(0, 11);

  let formatado = '';
  if (valor.length > 0) {
    formatado = '+55 (' + valor.slice(0, 2);
  }
  if (valor.length > 2) {
    formatado += ') ' + valor.slice(2, 7);
  }
  if (valor.length > 7) {
    formatado += '-' + valor.slice(7, 11);
  }

  e.target.value = formatado;
});

inputCpf.addEventListener('input', (e) => {
  let valor = e.target.value.replace(/\D/g, '');
  valor = valor.slice(0, 11);

  let formatado = '';
  if (valor.length > 0) {
    formatado = valor.slice(0, 3);
  }
  if (valor.length > 3) {
    formatado += '.' + valor.slice(3, 6);
  }
  if (valor.length > 6) {
    formatado += '.' + valor.slice(6, 9);
  }
  if (valor.length > 9) {
    formatado += '-' + valor.slice(9, 11);
  }

  e.target.value = formatado;
});

function validarNome(nome) {
  const partes = nome.trim().split(/\s+/);
  return partes.length >= 2 && partes.every(p => p.length >= 2);
}

function validarEmail(email) {
  const regex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
  return regex.test(email);
}

function validarTelefone(telefone) {
  const numeros = telefone.replace(/\D/g, '');
  const semPais = numeros.startsWith('55') ? numeros.slice(2) : numeros;
  return semPais.length === 11;
}

function validarCpf(cpf) {
  const numeros = cpf.replace(/\D/g, '');

  if (numeros.length !== 11) return false;

  if (/^(\d)\1{10}$/.test(numeros)) return false;

  let soma = 0;
  for (let i = 0; i < 9; i++) {
    soma += parseInt(numeros[i]) * (10 - i);
  }
  let resto = (soma * 10) % 11;
  if (resto === 10 || resto === 11) resto = 0;
  if (resto !== parseInt(numeros[9])) return false;

  soma = 0;
  for (let i = 0; i < 10; i++) {
    soma += parseInt(numeros[i]) * (11 - i);
  }
  resto = (soma * 10) % 11;
  if (resto === 10 || resto === 11) resto = 0;
  if (resto !== parseInt(numeros[10])) return false;

  return true;
}

function marcarValido(input) {
  input.classList.remove('invalido');
  input.classList.add('valido');
}

function marcarInvalido(input) {
  input.classList.remove('valido');
  input.classList.add('invalido');
}

function limparFeedback(input) {
  input.classList.remove('valido', 'invalido');
}

inputNome.addEventListener('blur', () => {
  if (inputNome.value.trim() === '') {
    limparFeedback(inputNome);
    return;
  }
  validarNome(inputNome.value) ? marcarValido(inputNome) : marcarInvalido(inputNome);
});

inputEmail.addEventListener('blur', () => {
  if (inputEmail.value.trim() === '') {
    limparFeedback(inputEmail);
    return;
  }
  validarEmail(inputEmail.value) ? marcarValido(inputEmail) : marcarInvalido(inputEmail);
});

inputTelefone.addEventListener('blur', () => {
  if (inputTelefone.value.trim() === '') {
    limparFeedback(inputTelefone);
    return;
  }
  validarTelefone(inputTelefone.value) ? marcarValido(inputTelefone) : marcarInvalido(inputTelefone);
});

inputCpf.addEventListener('blur', () => {
  if (inputCpf.value.trim() === '') {
    limparFeedback(inputCpf);
    return;
  }
  validarCpf(inputCpf.value) ? marcarValido(inputCpf) : marcarInvalido(inputCpf);
});

[inputNome, inputEmail, inputTelefone, inputCpf].forEach(input => {
  input.addEventListener('input', () => {
    limparFeedback(input);
    atualizarBotao();
  });
});

function formEstaValido() {
  return (
    validarNome(inputNome.value) &&
    validarEmail(inputEmail.value) &&
    validarTelefone(inputTelefone.value) &&
    validarCpf(inputCpf.value)
  );
}

function atualizarBotao() {
  if (formEstaValido()) {
    botao.disabled = false;
    botao.classList.add('pronto');
  } else {
    botao.disabled = true;
    botao.classList.remove('pronto');
  }
}

[inputNome, inputEmail, inputTelefone, inputCpf].forEach(input => {
  input.addEventListener('input', atualizarBotao);
  input.addEventListener('blur', atualizarBotao);
});

atualizarBotao();

form.addEventListener('submit', (e) => {
  e.preventDefault();

  if (!formEstaValido()) {
    alert('Por favor, preencha todos os campos corretamente.');
    return;
  }

  const usuario = {
    nome: inputNome.value.trim(),
    email: inputEmail.value.trim(),
    telefone: inputTelefone.value,
    cpf: inputCpf.value,
    criadoEm: new Date().toISOString()
  };

  const usuarios = JSON.parse(localStorage.getItem('usuarios') || '[]');
  usuarios.push(usuario);
  localStorage.setItem('usuarios', JSON.stringify(usuarios));

  botao.textContent = 'CADASTRANDO...';
  botao.disabled = true;

  setTimeout(() => {
    botao.textContent = '✓ CADASTRADO';

    setTimeout(() => {
     window.location.href = '../../biblioteca/biblioteca.html';  
    }, 1000);
  }, 800);

  console.log('Usuário cadastrado:', usuario);
  console.log('Todos os usuários:', usuarios);
});
