const form = document.getElementById('form-cadastro');
const inputNome = document.getElementById('nome');
const inputNomeArtistico = document.getElementById('nomeArtistico'); // só existe no cadastro de artista
const inputEmail = document.getElementById('email');
const inputTelefone = document.getElementById('telefone');
const inputSenha = document.getElementById('senha');
const inputConfirmar = document.getElementById('confirmarSenha');
const msgConfirmar = document.getElementById('msg-confirmar');
const botao = form.querySelector('button[type="submit"]');

// ===== Máscara do telefone =====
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

// ===== Validações =====
function validarNome(nome) {
  const partes = nome.trim().split(/\s+/);
  return partes.length >= 2 && partes.every(p => p.length >= 2);
}

function validarNomeArtistico(nome) {
  return nome.trim().length >= 2;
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

function validarSenha(senha) {
  return senha.length >= 8;
}

function validarConfirmacao(confirmacao) {
  return confirmacao !== '' && confirmacao === inputSenha.value;
}

// ===== Feedback visual =====
function marcarValido(input) {
  input.classList.remove('invalido');
  input.classList.add('valido');
}

function marcarInvalido(input) {
  input.classList.remove('valido');
  input.classList.add('invalido');
}

function limparFeedback(input) {
  input.classList.remove('valido', 'invalido', 'input-validation-error');

  // some com a mensagem de erro que veio do servidor para esse campo
  const erroServidor = input.parentElement.querySelector(`[data-valmsg-for="${input.name}"]`);
  if (erroServidor) {
    erroServidor.textContent = '';
  }
}

function avaliarConfirmacao() {
  if (inputConfirmar.value === '') {
    limparFeedback(inputConfirmar);
    msgConfirmar.classList.remove('visivel');
    return;
  }

  if (validarConfirmacao(inputConfirmar.value)) {
    marcarValido(inputConfirmar);
    msgConfirmar.classList.remove('visivel');
  } else {
    marcarInvalido(inputConfirmar);
    msgConfirmar.classList.add('visivel');
  }
}

// ===== Campos: validação ao sair do campo e ao digitar =====
const campos = [
  { input: inputNome, validar: validarNome },
  { input: inputEmail, validar: validarEmail },
  { input: inputTelefone, validar: validarTelefone },
  { input: inputSenha, validar: validarSenha }
];

if (inputNomeArtistico) {
  campos.push({ input: inputNomeArtistico, validar: validarNomeArtistico });
}

campos.forEach(({ input, validar }) => {
  input.addEventListener('blur', () => {
    if (input.value.trim() === '') {
      limparFeedback(input);
    } else {
      validar(input.value) ? marcarValido(input) : marcarInvalido(input);
    }
    atualizarBotao();
  });

  input.addEventListener('input', () => {
    limparFeedback(input);
    atualizarBotao();
  });
});

// Se a senha mudar depois de a confirmação já ter sido digitada, reavalia a confirmação
inputSenha.addEventListener('input', () => {
  if (inputConfirmar.value !== '') {
    avaliarConfirmacao();
  }
  atualizarBotao();
});

inputConfirmar.addEventListener('blur', () => {
  avaliarConfirmacao();
  atualizarBotao();
});

inputConfirmar.addEventListener('input', () => {
  limparFeedback(inputConfirmar);
  msgConfirmar.classList.remove('visivel');
  atualizarBotao();
});

// ===== Botão =====
function formEstaValido() {
  return (
    validarNome(inputNome.value) &&
    (!inputNomeArtistico || validarNomeArtistico(inputNomeArtistico.value)) &&
    validarEmail(inputEmail.value) &&
    validarTelefone(inputTelefone.value) &&
    validarSenha(inputSenha.value) &&
    validarConfirmacao(inputConfirmar.value)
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

atualizarBotao();

// ===== Envio =====
// Se algo estiver inválido, bloqueia o envio.
// Se estiver tudo certo, NÃO usamos preventDefault: o formulário é enviado
// por POST para a Controller (antes os dados iam para o localStorage).
form.addEventListener('submit', (e) => {
  if (!formEstaValido()) {
    e.preventDefault();
    alert('Por favor, preencha todos os campos corretamente.');
  }
});